namespace ApiFut.DTOS
{
    public class LigaComTimesDto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Pais { get; set; } = null!;
        public List<TimeSimplesDto> Times { get; set; } = new();
    }
}