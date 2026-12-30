namespace ProjektService;

public class Booking
{
    // Name
    public required string Customer { get; set; }

    // When does it start? 
    public DateTime Start { get; set; }
    
    // When does it End?
    public DateTime End { get; set; }
    
    // Notes
    public string? Notes { get; set; }
        
    /* Which bike */
    public required string Brand { get; set; }
    
    /* Is it electric? */
    public bool IsElectric { get; set; }

    /* What service was selected? */
    public int ServiceNumber { get; set; }

    /* Status */
    public enum ServiceStatus
    {
        Booked,
        Finished,
        Cancelled
    }
    
    public ServiceStatus Status { get; set; }
}
