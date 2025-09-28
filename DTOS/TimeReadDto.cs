
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ApiFut.DTOS
{
public class TimeReadDto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Pais { get; set; }
    public List<LigaSimplesDto> Ligas { get; set; } = new List<LigaSimplesDto>();
    public int? LigaId { get; set; }  // agora aceita nulo
    public string? LigaNome { get; set; }
}


}
