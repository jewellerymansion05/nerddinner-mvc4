using System.ComponentModel.DataAnnotations;

namespace NerdDinner.Models;

public class Dinner
{
    public int DinnerID { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(50, ErrorMessage = "Title may not be longer than 50 characters")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Event Date")]
    public DateTime EventDate { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(256)]
    [DataType(DataType.MultilineText)]
    public string Description { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Host's Name")]
    public string HostedBy { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    [Display(Name = "Contact Info")]
    public string ContactPhone { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [Display(Name = "Address, City, State, ZIP")]
    public string Address { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public ICollection<RSVP> RSVPs { get; set; } = new List<RSVP>();

    public bool IsHostedBy(string? userName) =>
        string.Equals(HostedBy, userName, StringComparison.Ordinal);

    public bool IsUserRegistered(string? userName) =>
        RSVPs.Any(r => r.AttendeeName == userName);
}
