using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Extentions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReconDevTrack.Models
{
    public class UserConnection
    {

        [Key]
        public string ChatId { get; set; } = Convert.ToBase64String(Guid.NewGuid().ToByteArray());

        public virtual ReconDevTrackUser ConnectedUser { get; set; } // Consider renaming this to 'User' or 'ConnectedUser' for clarity
        public ProjectEnums.RoomType Room { get; set; } = (ProjectEnums.RoomType)1;      
        public Guid RoomStateId { get; set; } // Foreign key
        public virtual RoomState RoomState { get; set; } // Navigation property


    }

}
