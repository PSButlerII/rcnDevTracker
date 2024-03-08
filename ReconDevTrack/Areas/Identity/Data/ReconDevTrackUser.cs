using Microsoft.AspNetCore.Identity;
using ReconDevTrack.Models;

namespace ReconDevTrack.Areas.Identity.Data;

// Add profile data for application users by adding properties to the ReconDevTrackUser class
public class ReconDevTrackUser : IdentityUser
{

    public string FirstName { get; set; }


    public string LastName { get; set; }

    //[PersonalData]
    //[Column(TypeName = "nvarchar(100)")]
    //public string Address { get; set; }

    //[PersonalData]
    //[Column(TypeName = "nvarchar(100)")]
    //public string UserName { get; set; }

    public string City { get; set; }


    public string State { get; set; }


    public string Zip { get; set; }


    public string Country { get; set; }

    //[PersonalData]
    //[Column(TypeName = "nvarchar(100)")]
    //public string Phone { get; set; }
    // Computed Full Name property
    public string FullName => $"{FirstName} {LastName}";
    public virtual ICollection<Event> Events { get; set; }
}

