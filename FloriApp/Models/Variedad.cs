using SQLite;

namespace FloriApp.Models;

/// <summary>
/// Representa una variedad de rosa cultivada en la finca y su rango válido de longitud.
/// </summary>
[Table("Variedad")]
public class Variedad
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(100), NotNull]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(60), NotNull]
    public string Color { get; set; } = string.Empty;

    public int LongitudMinCm { get; set; }

    public int LongitudMaxCm { get; set; }

    [Ignore]
    public string RangoDisplay => $"{LongitudMinCm} - {LongitudMaxCm} cm";

    [Ignore]
    public string DescripcionCompleta => $"{Nombre} ({Color}) • {RangoDisplay}";
}
