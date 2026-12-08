using FloriApp.Models;
using SQLite;

namespace FloriApp.Data;

/// <summary>
/// Servicio de persistencia local SQLite para FloriApp (operación 100% sin conexión).
/// </summary>
public class FloriAppDatabase
{
    private readonly SQLiteAsyncConnection _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _isInitialized;

    public FloriAppDatabase()
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "floriapp.db3");
        _database = new SQLiteAsyncConnection(
            dbPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
    }

    private async Task EnsureInitializedAsync()
    {
        if (_isInitialized)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_isInitialized)
                return;

            await _database.CreateTableAsync<Variedad>();
            await _database.CreateTableAsync<Caja>();
            await _database.CreateTableAsync<Bonche>();

            await SeedVariedadesSiVaciaAsync();
            _isInitialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    private async Task SeedVariedadesSiVaciaAsync()
    {
        var count = await _database.Table<Variedad>().CountAsync();
        if (count > 0)
            return;

        var variedadesEjemplo = new List<Variedad>
        {
            new() { Nombre = "Freedom", Color = "Rojo", LongitudMinCm = 40, LongitudMaxCm = 90 },
            new() { Nombre = "Explorer", Color = "Rojo Oscuro", LongitudMinCm = 50, LongitudMaxCm = 90 },
            new() { Nombre = "Mondial", Color = "Blanco Crema", LongitudMinCm = 40, LongitudMaxCm = 80 },
            new() { Nombre = "Playa Blanca", Color = "Blanco Puro", LongitudMinCm = 50, LongitudMaxCm = 80 },
            new() { Nombre = "Pink Floyd", Color = "Fucsia", LongitudMinCm = 50, LongitudMaxCm = 90 },
            new() { Nombre = "Vendela", Color = "Marfil", LongitudMinCm = 40, LongitudMaxCm = 70 },
            new() { Nombre = "Brighton", Color = "Amarillo", LongitudMinCm = 40, LongitudMaxCm = 70 },
            new() { Nombre = "Kahala", Color = "Durazno", LongitudMinCm = 50, LongitudMaxCm = 80 }
        };

        await _database.InsertAllAsync(variedadesEjemplo);
    }

    #region Variedades

    public async Task<List<Variedad>> GetVariedadesAsync()
    {
        await EnsureInitializedAsync();
        return await _database.Table<Variedad>()
            .OrderBy(v => v.Nombre)
            .ToListAsync();
    }

    public async Task<Variedad?> GetVariedadByIdAsync(int id)
    {
        await EnsureInitializedAsync();
        return await _database.Table<Variedad>()
            .Where(v => v.Id == id)
            .FirstOrDefaultAsync();
    }

    #endregion

    #region Cajas

    public async Task<List<CajaResumen>> GetCajasResumenAsync(string? filtroEstado = null)
    {
        await EnsureInitializedAsync();

        var query = _database.Table<Caja>();
        if (!string.IsNullOrWhiteSpace(filtroEstado) && filtroEstado != "Todas")
            query = query.Where(c => c.Estado == filtroEstado);

        var cajas = await query.OrderByDescending(c => c.Id).ToListAsync();
        var bonches = await _database.Table<Bonche>().ToListAsync();
        var bonchesPorCaja = bonches.GroupBy(b => b.CajaId).ToDictionary(g => g.Key, g => g.ToList());

        var resultado = new List<CajaResumen>(cajas.Count);
        foreach (var caja in cajas)
        {
            bonchesPorCaja.TryGetValue(caja.Id, out var listaBonches);
            listaBonches ??= [];

            var validos = listaBonches.Where(b => !b.Rechazado).ToList();
            resultado.Add(new CajaResumen
            {
                Caja = caja,
                BonchesValidos = validos.Count,
                CapacidadMaxima = caja.CapacidadMaxima,
                TotalTallos = validos.Sum(b => b.Tallos),
                VariedadesDistintas = validos.Select(b => b.VariedadId).Distinct().Count(),
                BonchesRechazados = listaBonches.Count(b => b.Rechazado)
            });
        }

        return resultado;
    }

    public async Task<Caja?> GetCajaByIdAsync(int cajaId)
    {
        await EnsureInitializedAsync();
        return await _database.Table<Caja>()
            .Where(c => c.Id == cajaId)
            .FirstOrDefaultAsync();
    }

    public async Task<OperacionResultado> SaveCajaAsync(Caja caja)
    {
        await EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(caja.Cliente))
            return new OperacionResultado(false, "El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(caja.CodigoEtiqueta))
            return new OperacionResultado(false, "El código de etiqueta es obligatorio.");

        var tipo = caja.TipoCaja?.Trim().ToUpperInvariant();
        if (tipo != Caja.TipoQB && tipo != Caja.TipoHB)
            return new OperacionResultado(false, "El tipo de caja debe ser QB o HB.");

        caja.Cliente = caja.Cliente.Trim();
        caja.CodigoEtiqueta = caja.CodigoEtiqueta.Trim().ToUpperInvariant();
        caja.TipoCaja = tipo;

        var duplicado = await _database.Table<Caja>()
            .Where(c => c.CodigoEtiqueta == caja.CodigoEtiqueta && c.Id != caja.Id)
            .FirstOrDefaultAsync();
        if (duplicado is not null)
            return new OperacionResultado(false, $"Ya existe una caja con la etiqueta '{caja.CodigoEtiqueta}'.");

        if (caja.Id == 0)
        {
            caja.Estado = Caja.EstadoArmando;
            caja.FechaCierre = null;
            await _database.InsertAsync(caja);
            return new OperacionResultado(true, "Caja registrada correctamente.");
        }

        var existente = await GetCajaByIdAsync(caja.Id);
        if (existente is null)
            return new OperacionResultado(false, "No se encontró la caja seleccionada.");

        if (existente.EsCerrada)
            return new OperacionResultado(false, "No se puede editar una caja cerrada. Reábrala primero.");

        // Validar si cambió de HB a QB y excede el máximo de 4 bonches válidos
        var bonchesValidos = await _database.Table<Bonche>()
            .Where(b => b.CajaId == caja.Id && !b.Rechazado)
            .CountAsync();
        if (bonchesValidos > caja.CapacidadMaxima)
        {
            return new OperacionResultado(
                false,
                $"No se puede cambiar a {caja.TipoCaja} porque la caja ya tiene {bonchesValidos} bonches válidos (máximo {caja.CapacidadMaxima}).");
        }

        caja.Estado = existente.Estado;
        caja.FechaCierre = existente.FechaCierre;
        caja.UltimoMotivoReapertura = existente.UltimoMotivoReapertura;
        await _database.UpdateAsync(caja);
        return new OperacionResultado(true, "Caja actualizada correctamente.");
    }

    public async Task<OperacionResultado> CerrarCajaAsync(int cajaId)
    {
        await EnsureInitializedAsync();

        var caja = await GetCajaByIdAsync(cajaId);
        if (caja is null)
            return new OperacionResultado(false, "No se encontró la caja.");

        if (caja.EsCerrada)
            return new OperacionResultado(false, "La caja ya se encuentra cerrada.");

        var bonchesValidos = await _database.Table<Bonche>()
            .Where(b => b.CajaId == cajaId && !b.Rechazado)
            .CountAsync();

        if (bonchesValidos == 0)
        {
            return new OperacionResultado(
                false,
                "No se puede cerrar una caja vacía o que únicamente contenga bonches rechazados.");
        }

        caja.Estado = Caja.EstadoCerrada;
        caja.FechaCierre = DateTime.Now;
        await _database.UpdateAsync(caja);

        return new OperacionResultado(true, "Caja cerrada correctamente.");
    }

    public async Task<OperacionResultado> ReabrirCajaAsync(int cajaId, string? motivo)
    {
        await EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(motivo))
            return new OperacionResultado(false, "Debe ingresar un motivo obligatorio para reabrir la caja.");

        var caja = await GetCajaByIdAsync(cajaId);
        if (caja is null)
            return new OperacionResultado(false, "No se encontró la caja.");

        if (!caja.EsCerrada)
            return new OperacionResultado(false, "La caja ya está en estado Armando.");

        caja.Estado = Caja.EstadoArmando;
        caja.FechaCierre = null;
        caja.UltimoMotivoReapertura = motivo.Trim();
        await _database.UpdateAsync(caja);

        return new OperacionResultado(true, "Caja reabierta correctamente.");
    }

    public async Task<OperacionResultado> DeleteCajaAsync(int cajaId)
    {
        await EnsureInitializedAsync();

        var caja = await GetCajaByIdAsync(cajaId);
        if (caja is null)
            return new OperacionResultado(false, "No se encontró la caja.");

        if (caja.EsCerrada)
            return new OperacionResultado(false, "No se puede eliminar una caja cerrada.");

        await _database.ExecuteAsync("DELETE FROM Bonche WHERE CajaId = ?", cajaId);
        await _database.DeleteAsync(caja);
        return new OperacionResultado(true, "Caja eliminada.");
    }

    #endregion

    #region Bonches

    public async Task<List<BoncheDetalle>> GetBonchesByCajaAsync(int cajaId)
    {
        await EnsureInitializedAsync();

        var bonches = await _database.Table<Bonche>()
            .Where(b => b.CajaId == cajaId)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        var variedades = await GetVariedadesAsync();
        var mapVariedades = variedades.ToDictionary(v => v.Id);

        return bonches.Select(b =>
        {
            mapVariedades.TryGetValue(b.VariedadId, out var variedad);
            return new BoncheDetalle
            {
                Bonche = b,
                VariedadNombre = variedad?.Nombre ?? "Desconocida",
                VariedadColor = variedad?.Color ?? "-"
            };
        }).ToList();
    }

    public async Task<Bonche?> GetBoncheByIdAsync(int boncheId)
    {
        await EnsureInitializedAsync();
        return await _database.Table<Bonche>()
            .Where(b => b.Id == boncheId)
            .FirstOrDefaultAsync();
    }

    public async Task<CajaEstadisticas> GetEstadisticasCajaAsync(int cajaId)
    {
        await EnsureInitializedAsync();

        var caja = await GetCajaByIdAsync(cajaId);
        var bonches = await _database.Table<Bonche>()
            .Where(b => b.CajaId == cajaId)
            .ToListAsync();

        var validos = bonches.Where(b => !b.Rechazado).ToList();
        return new CajaEstadisticas
        {
            BonchesValidos = validos.Count,
            CapacidadMaxima = caja?.CapacidadMaxima ?? 4,
            TotalTallos = validos.Sum(b => b.Tallos),
            VariedadesDistintas = validos.Select(b => b.VariedadId).Distinct().Count(),
            BonchesRechazados = bonches.Count(b => b.Rechazado)
        };
    }

    public async Task<OperacionResultado> SaveBoncheAsync(Bonche bonche)
    {
        await EnsureInitializedAsync();

        var caja = await GetCajaByIdAsync(bonche.CajaId);
        if (caja is null)
            return new OperacionResultado(false, "La caja asociada no existe.");

        if (caja.EsCerrada)
            return new OperacionResultado(false, "No se pueden agregar ni editar bonches en una caja cerrada.");

        var variedad = await GetVariedadByIdAsync(bonche.VariedadId);
        if (variedad is null)
            return new OperacionResultado(false, "Seleccione una variedad válida.");

        if (string.IsNullOrWhiteSpace(bonche.Bloque))
            return new OperacionResultado(false, "El bloque es obligatorio.");

        if (string.IsNullOrWhiteSpace(bonche.Cosechador))
            return new OperacionResultado(false, "El nombre del cosechador es obligatorio.");

        if (bonche.LongitudCm < variedad.LongitudMinCm || bonche.LongitudCm > variedad.LongitudMaxCm)
        {
            return new OperacionResultado(
                false,
                $"La longitud para {variedad.Nombre} debe estar entre {variedad.LongitudMinCm} cm y {variedad.LongitudMaxCm} cm.");
        }

        // Regla de negocio: 25 tallos, excepto 80 cm o más que tienen 20
        bonche.Tallos = Bonche.CalcularTallosPorLongitud(bonche.LongitudCm);
        bonche.Bloque = bonche.Bloque.Trim();
        bonche.Cosechador = bonche.Cosechador.Trim();

        if (bonche.Rechazado)
        {
            if (string.IsNullOrWhiteSpace(bonche.CausaRechazo))
                return new OperacionResultado(false, "Debe indicar la causa del rechazo.");
            bonche.CausaRechazo = bonche.CausaRechazo.Trim();
        }
        else
        {
            bonche.CausaRechazo = string.Empty;

            // Validar capacidad de la caja (los rechazados no cuentan)
            var bonchesValidosActuales = await _database.Table<Bonche>()
                .Where(b => b.CajaId == caja.Id && !b.Rechazado && b.Id != bonche.Id)
                .CountAsync();

            if (bonchesValidosActuales >= caja.CapacidadMaxima)
            {
                return new OperacionResultado(
                    false,
                    $"La caja {caja.TipoCaja} ya alcanzó su capacidad máxima de {caja.CapacidadMaxima} bonches válidos.");
            }
        }

        if (bonche.Id == 0)
        {
            await _database.InsertAsync(bonche);
            return new OperacionResultado(true, "Bonche registrado correctamente.");
        }

        await _database.UpdateAsync(bonche);
        return new OperacionResultado(true, "Bonche actualizado correctamente.");
    }

    public async Task<OperacionResultado> DeleteBoncheAsync(int boncheId)
    {
        await EnsureInitializedAsync();

        var bonche = await GetBoncheByIdAsync(boncheId);
        if (bonche is null)
            return new OperacionResultado(false, "No se encontró el bonche.");

        var caja = await GetCajaByIdAsync(bonche.CajaId);
        if (caja is not null && caja.EsCerrada)
            return new OperacionResultado(false, "No se puede eliminar un bonche de una caja cerrada.");

        await _database.DeleteAsync(bonche);
        return new OperacionResultado(true, "Bonche eliminado.");
    }

    #endregion

    #region Reportes

    public async Task<List<RechazoReporteItem>> GetReporteRechazosAsync(string? filtroTexto = null)
    {
        await EnsureInitializedAsync();

        var rechazados = await _database.Table<Bonche>()
            .Where(b => b.Rechazado)
            .OrderByDescending(b => b.Id)
            .ToListAsync();

        if (rechazados.Count == 0)
            return [];

        var cajas = (await _database.Table<Caja>().ToListAsync()).ToDictionary(c => c.Id);
        var variedades = (await GetVariedadesAsync()).ToDictionary(v => v.Id);

        var items = rechazados.Select(b =>
        {
            cajas.TryGetValue(b.CajaId, out var caja);
            variedades.TryGetValue(b.VariedadId, out var variedad);

            return new RechazoReporteItem
            {
                BoncheId = b.Id,
                CajaId = b.CajaId,
                CodigoEtiqueta = caja?.CodigoEtiqueta ?? "-",
                Cliente = caja?.Cliente ?? "-",
                VariedadNombre = variedad?.Nombre ?? "Desconocida",
                VariedadColor = variedad?.Color ?? "-",
                Bloque = b.Bloque,
                Cosechador = b.Cosechador,
                LongitudCm = b.LongitudCm,
                Tallos = b.Tallos,
                CausaRechazo = string.IsNullOrWhiteSpace(b.CausaRechazo) ? "Sin causa" : b.CausaRechazo
            };
        });

        if (!string.IsNullOrWhiteSpace(filtroTexto))
        {
            var term = filtroTexto.Trim();
            items = items.Where(i =>
                i.CausaRechazo.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.VariedadNombre.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.Cosechador.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.Bloque.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.CodigoEtiqueta.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return items.ToList();
    }

    #endregion
}
