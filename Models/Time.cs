using System.Collections.Generic;

namespace ApiFut.Models
{
    public class Time
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;

        // Relacionamento muitos-para-muitos via TimeLiga
        public ICollection<TimeLiga> TimeLigas { get; set; } = new List<TimeLiga>();
    }
}
