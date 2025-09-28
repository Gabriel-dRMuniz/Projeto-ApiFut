using System.Text.Json.Serialization;

namespace ApiFut.Models
{
public class TimeLiga
{
    public int TimeId { get; set; }
    public Time Time { get; set; }

    public int LigaId { get; set; }
    [JsonIgnore]
    public Liga Liga { get; set; }
}
}