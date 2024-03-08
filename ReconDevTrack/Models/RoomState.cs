using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ReconDevTrack.Areas.Identity.Data;
using ReconDevTrack.Extentions;

namespace ReconDevTrack.Models
{
    public class RoomState
    {
        [Key]
        public Guid RoomStateId { get; set; } = Guid.NewGuid();

        public ProjectEnums.RoomType Room { get; set; } = (ProjectEnums.RoomType)1;
        public bool IsRoomInUse { get; set; } = false;
        public string SessionOwnerId { get; set; }
        public int MaxUsers { get; set; } = 5;
        public int NumberOfUsers { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;
        public virtual ReconDevTrackUser SessionOwner { get; set; }
        public virtual ICollection<UserConnection> Occupants { get; set; } = new List<UserConnection>();
        
    }
}
