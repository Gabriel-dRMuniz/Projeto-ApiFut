using ApiFut.Models;

public class Liga
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Pais { get; set; }
    public ICollection<Time> Times { get; set; } = new List<Time>();
    public ICollection<TimeLiga> TimeLigas { get; set; } = new List<TimeLiga>();
}
