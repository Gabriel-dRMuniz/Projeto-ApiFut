using System.Collections.Generic;

namespace ApiFut.DTOS
{
    public class LigaComTimesDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Pais { get; set; } = string.Empty;
        public List<TimeSimplesDto> Times { get; set; } = new List<TimeSimplesDto>();
    }
}
