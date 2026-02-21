namespace BackEnd.Models;
public class Appointment
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int ServiceId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    

    // Navigation properties
    public Customer? Customer { get; set; }
    public Service? Service { get; set; }
}