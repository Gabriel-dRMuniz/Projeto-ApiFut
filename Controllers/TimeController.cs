using ApiFut.Context;
using ApiFut.DTOS;
using ApiFut.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiFut.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeController : ControllerBase
    {
        private readonly FutebolContext _context;
        private readonly IMapper _mapper;

        public TimeController(FutebolContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/time
        [HttpGet]
        public IActionResult ObterTodos()
        {
            var times = _context.Times
                .Include(t => t.TimeLigas)
                .ThenInclude(tl => tl.Liga)
                .ToList();

            var timesDto = times.Select(t => new TimeReadDto
            {
                Id = t.Id,
                Nome = t.Nome,
                Pais = t.Pais,
                Ligas = t.TimeLigas.Select(tl => new LigaSimplesDto
                {
                    Id = tl.Liga.Id,
                    Nome = tl.Liga.Nome
                }).ToList()
            });

            return Ok(timesDto);
        }

        // GET: api/time/5
        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var time = _context.Times
                .Include(t => t.TimeLigas)
                .ThenInclude(tl => tl.Liga)
                .FirstOrDefault(t => t.Id == id);

            if (time == null)
                return NotFound("Time não encontrado");

            var timeDto = new TimeReadDto
            {
                Id = time.Id,
                Nome = time.Nome,
                Pais = time.Pais,
                Ligas = time.TimeLigas.Select(tl => new LigaSimplesDto
                {
                    Id = tl.Liga.Id,
                    Nome = tl.Liga.Nome
                }).ToList()
            };

            return Ok(timeDto);
        }

        // POST: api/time
        [HttpPost]
        public IActionResult Create([FromBody] TimeCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novoTime = _mapper.Map<Time>(dto);
            _context.Times.Add(novoTime);
            _context.SaveChanges();

            // Associa ligas
            if (dto.LigaIds != null && dto.LigaIds.Any())
            {
                foreach (var ligaId in dto.LigaIds)
                {
                    _context.TimeLigas.Add(new TimeLiga
                    {
                        TimeId = novoTime.Id,
                        LigaId = ligaId
                    });
                }
                _context.SaveChanges();
            }

            return CreatedAtAction(nameof(ObterPorId), new { id = novoTime.Id }, novoTime);
        }

        // PUT: api/time/5
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] TimeCreateDto dto)
        {
            var time = _context.Times
                .Include(t => t.TimeLigas)
                .FirstOrDefault(t => t.Id == id);

            if (time == null)
                return NotFound("Time não encontrado");

            time.Nome = dto.Nome;
            time.Pais = dto.Pais;

            // Remove associações antigas
            var antigas = time.TimeLigas.ToList();
            _context.TimeLigas.RemoveRange(antigas);

            // Adiciona novas associações
            if (dto.LigaIds != null && dto.LigaIds.Any())
            {
                foreach (var ligaId in dto.LigaIds)
                {
                    _context.TimeLigas.Add(new TimeLiga
                    {
                        TimeId = id,
                        LigaId = ligaId
                    });
                }
            }

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE: api/time/5
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var time = _context.Times.Find(id);
            if (time == null)
                return NotFound("Time não encontrado");

            _context.Times.Remove(time);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
