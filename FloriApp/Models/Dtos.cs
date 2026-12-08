namespace FloriApp.Models;

public record OperacionResultado(bool Exito, string Mensaje = "");

public class CajaEstadisticas
{
    public int BonchesValidos { get; set; }
    public int CapacidadMaxima { get; set; }
    public int TotalTallos { get; set; }
    public int VariedadesDistintas { get; set; }
    public int BonchesRechazados { get; set; }

    public double Progreso => CapacidadMaxima > 0
        ? Math.Min(1.0, (double)BonchesValidos / CapacidadMaxima)
        : 0;

    public string CapacidadTexto => $"{BonchesValidos} / {CapacidadMaxima} bonches";
}

public class CajaResumen
{
    public Caja Caja { get; set; } = new();
    public int BonchesValidos { get; set; }
    public int CapacidadMaxima { get; set; }
    public int TotalTallos { get; set; }
    public int VariedadesDistintas { get; set; }
    public int BonchesRechazados { get; set; }

    public int Id => Caja.Id;
    public string Cliente => Caja.Cliente;
    public string TipoCaja => Caja.TipoCaja;
    public string CodigoEtiqueta => Caja.CodigoEtiqueta;
    public string Estado => Caja.Estado;
    public bool EsCerrada => Caja.EsCerrada;
    public DateTime? FechaCierre => Caja.FechaCierre;

    public string ResumenConteo => $"{BonchesValidos}/{CapacidadMaxima} bonches • {TotalTallos} tallos • {VariedadesDistintas} var.";
    public string FechaCierreTexto => FechaCierre.HasValue
        ? $"Cerrada: {FechaCierre.Value:dd/MM/yyyy HH:mm}"
        : "En armado";

    public double Progreso => CapacidadMaxima > 0
        ? Math.Min(1.0, (double)BonchesValidos / CapacidadMaxima)
        : 0;

    public Color EstadoFondoColor => EsCerrada ? Color.FromArgb("#FCE8EE") : Color.FromArgb("#E8F5EE");
    public Color EstadoTextoColor => EsCerrada ? Color.FromArgb("#9E1B42") : Color.FromArgb("#2E7D5B");
    public Color TipoFondoColor => TipoCaja == Caja.TipoHB ? Color.FromArgb("#F3E8FF") : Color.FromArgb("#FFF3E0");
    public Color TipoTextoColor => TipoCaja == Caja.TipoHB ? Color.FromArgb("#6B21A8") : Color.FromArgb("#B45309");
}

public class BoncheDetalle
{
    public Bonche Bonche { get; set; } = new();
    public string VariedadNombre { get; set; } = string.Empty;
    public string VariedadColor { get; set; } = string.Empty;

    public int Id => Bonche.Id;
    public int CajaId => Bonche.CajaId;
    public int VariedadId => Bonche.VariedadId;
    public string Bloque => Bonche.Bloque;
    public string Cosechador => Bonche.Cosechador;
    public int Tallos => Bonche.Tallos;
    public int LongitudCm => Bonche.LongitudCm;
    public bool Rechazado => Bonche.Rechazado;
    public string CausaRechazo => Bonche.CausaRechazo;

    public string TituloVariedad => $"{VariedadNombre} ({VariedadColor})";
    public string DetalleMedidas => $"{LongitudCm} cm • {Tallos} tallos";
    public string DetalleOrigen => $"Bloque {Bloque} • Cosechador: {Cosechador}";
    public string CausaTexto => string.IsNullOrWhiteSpace(CausaRechazo) ? "Sin causa especificada" : CausaRechazo;
    public Color BordeColor => Rechazado ? Color.FromArgb("#E57373") : Color.FromArgb("#F0E2E6");
    public Color FondoColor => Rechazado ? Color.FromArgb("#FFF5F5") : Colors.White;
}

public class RechazoReporteItem
{
    public int BoncheId { get; set; }
    public int CajaId { get; set; }
    public string CodigoEtiqueta { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public string VariedadNombre { get; set; } = string.Empty;
    public string VariedadColor { get; set; } = string.Empty;
    public string Bloque { get; set; } = string.Empty;
    public string Cosechador { get; set; } = string.Empty;
    public int LongitudCm { get; set; }
    public int Tallos { get; set; }
    public string CausaRechazo { get; set; } = string.Empty;

    public string CajaTexto => $"Caja {CodigoEtiqueta} ({Cliente})";
    public string VariedadTexto => $"{VariedadNombre} ({VariedadColor}) • {LongitudCm} cm • {Tallos} tallos";
    public string OrigenTexto => $"Bloque {Bloque} • Cosechador: {Cosechador}";
}
