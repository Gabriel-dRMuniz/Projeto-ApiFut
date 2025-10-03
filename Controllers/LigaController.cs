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
    public class LigaController : ControllerBase
    {
        private readonly FutebolContext _context;
        private readonly IMapper _mapper;

        public LigaController(FutebolContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/liga
        [HttpGet]
        public IActionResult ObterTodas()
        {
            var ligas = _context.Ligas.ToList();
            var ligasDto = _mapper.Map<List<LigaReadDto>>(ligas);
            return Ok(ligasDto);
        }

        // GET: api/liga/com-times
        [HttpGet("com-times")]
        public IActionResult ObterLigasComTimes()
        {
            var ligas = _context.Ligas
                .Include(l => l.TimeLigas)
                .ThenInclude(tl => tl.Time)
                .ToList();

            var ligasComTimesDto = ligas.Select(l => new LigaComTimesDto
            {
                Id = l.Id,
                Nome = l.Nome,
                Pais = l.Pais,
                Times = l.TimeLigas.Select(tl => new TimeSimplesDto
                {
                    Id = tl.Time.Id,
                    Nome = tl.Time.Nome,
                    Pais = tl.Time.Pais
                }).ToList()
            }).ToList();

            return Ok(ligasComTimesDto);
        }

        // GET: api/liga/5
        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var liga = _context.Ligas.Find(id);
            if (liga == null)
                return NotFound("Liga não encontrada");

            var ligaDto = _mapper.Map<LigaReadDto>(liga);
            return Ok(ligaDto);
        }

        // POST: api/liga
        [HttpPost]
        public IActionResult Create([FromBody] LigaCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novaLiga = _mapper.Map<Liga>(dto);
            _context.Ligas.Add(novaLiga);
            _context.SaveChanges();

            return CreatedAtAction(nameof(ObterPorId), new { id = novaLiga.Id }, novaLiga);
        }

        // PUT: api/liga/5
        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] LigaCreateDto dto)
        {
            var liga = _context.Ligas.Find(id);
            if (liga == null)
                return NotFound("Liga não encontrada");

            _mapper.Map(dto, liga);
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/liga/5
        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            var liga = _context.Ligas.Find(id);
            if (liga == null)
                return NotFound("Liga não encontrada");

            _context.Ligas.Remove(liga);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
