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
    
        
    /* Which bike, and is it electric? */
    /* What should be done? */
    /* Status */
}