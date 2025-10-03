using System.Collections.Generic;

namespace ApiFut.DTOS
{
    public class TimeReadDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;

        // Ligas associadas
        public List<LigaSimplesDto> Ligas { get; set; } = new List<LigaSimplesDto>();
    }
}
