using SQLite;

namespace FloriApp.Models;

/// <summary>
/// Representa una caja de empaque de rosas (QB o HB).
/// </summary>
[Table("Caja")]
public class Caja
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(120), NotNull]
    public string Cliente { get; set; } = string.Empty;

    /// <summary>
    /// Tipo de caja: "QB" (máximo 4 bonches) o "HB" (máximo 8 bonches).
    /// </summary>
    [MaxLength(10), NotNull]
    public string TipoCaja { get; set; } = "QB";

    [MaxLength(60), NotNull]
    public string CodigoEtiqueta { get; set; } = string.Empty;

    /// <summary>
    /// Estado de la caja: "Armando" o "Cerrada".
    /// </summary>
    [MaxLength(20), NotNull]
    public string Estado { get; set; } = EstadoArmando;

    public DateTime? FechaCierre { get; set; }

    /// <summary>
    /// Último motivo registrado al reabrir una caja cerrada.
    /// </summary>
    [MaxLength(250)]
    public string? UltimoMotivoReapertura { get; set; }

    public const string EstadoArmando = "Armando";
    public const string EstadoCerrada = "Cerrada";
    public const string TipoQB = "QB";
    public const string TipoHB = "HB";

    [Ignore]
    public int CapacidadMaxima => string.Equals(TipoCaja, TipoHB, StringComparison.OrdinalIgnoreCase) ? 8 : 4;

    [Ignore]
    public bool EsCerrada => string.Equals(Estado, EstadoCerrada, StringComparison.OrdinalIgnoreCase);

    [Ignore]
    public string TipoCajaDescripcion => TipoCaja == TipoHB
        ? "HB • Media Caja (máx. 8 bonches)"
        : "QB • Cuarto de Caja (máx. 4 bonches)";
}
