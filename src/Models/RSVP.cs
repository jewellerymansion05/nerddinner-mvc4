namespace NerdDinner.Models;

public class RSVP
{
    public int RsvpID { get; set; }
    public int DinnerID { get; set; }
    public string AttendeeName { get; set; } = string.Empty;
    public Dinner? Dinner { get; set; }
}
