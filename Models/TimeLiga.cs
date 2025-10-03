using System.Text.Json.Serialization;

namespace ApiFut.Models
{
    public class TimeLiga
    {
        public int TimeId { get; set; }

        [JsonIgnore] 
        public Time Time { get; set; }

        public int LigaId { get; set; }

        public Liga Liga { get; set; } 
    }
}
