using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization; 

namespace ApiFut.Models
{
    public class Time
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public string Pais { get; set; }
        public int? LigaId { get; set; }
        public Liga? Liga { get; set; }
        public List<TimeLiga> TimeLigas { get; set; } = new List<TimeLiga>();

    }
}
