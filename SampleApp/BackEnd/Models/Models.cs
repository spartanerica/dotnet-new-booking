namespace BackEnd.Models;
public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal DurationMinutes { get; set; } = 30;
}