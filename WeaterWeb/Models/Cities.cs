namespace WeaterWeb.Models
{
    public class Cities
    {
        public int Id { get; set; }
        public string? NameCity { get; set; }
        public DateOnly Date { get; set; }
        public int TemperatureC { get; set; }
        public string? Summary { get; set; }
        public int TemperatureF { get; set; }
    }
}
