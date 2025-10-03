using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ApiFut.DTOS
{
    public class TimeCreateDto
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Pais { get; set; } = string.Empty;

        // Lista de IDs de ligas (muitos-para-muitos)
        public List<int> LigaIds { get; set; } = new List<int>();
    }
}
