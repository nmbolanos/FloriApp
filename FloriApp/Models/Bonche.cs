using SQLite;

namespace FloriApp.Models;

/// <summary>
/// Representa un bonche de rosas asignado a una caja.
/// </summary>
[Table("Bonche")]
public class Bonche
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int CajaId { get; set; }

    [Indexed, NotNull]
    public int VariedadId { get; set; }

    [MaxLength(40), NotNull]
    public string Bloque { get; set; } = string.Empty;

    [MaxLength(100), NotNull]
    public string Cosechador { get; set; } = string.Empty;

    public int Tallos { get; set; }

    public int LongitudCm { get; set; }

    public bool Rechazado { get; set; }

    [MaxLength(200)]
    public string CausaRechazo { get; set; } = string.Empty;

    /// <summary>
    /// Regla de negocio: 20 tallos para longitudes de 80 cm o más; 25 tallos en caso contrario.
    /// </summary>
    public static int CalcularTallosPorLongitud(int longitudCm) => longitudCm >= 80 ? 20 : 25;
}
