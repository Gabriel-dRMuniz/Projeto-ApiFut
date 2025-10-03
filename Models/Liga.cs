using System.Collections.Generic;

namespace ApiFut.Models
{
    public class Liga
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;

        public ICollection<TimeLiga> TimeLigas { get; set; } = new List<TimeLiga>();
    }
}
