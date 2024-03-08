using System.ComponentModel.DataAnnotations;

namespace ReconDevTrack.Models
{
    public class Cart
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
    }

}
