using System.ComponentModel.DataAnnotations;

namespace ReconDevTrack.Models
{
    public class Location
    {
        [Key]
        public int Id { get; set; } = new int();
        public string Name { get; set; }

        //Relational data
        public virtual ICollection<Event> Events { get; set; }
    }


}
