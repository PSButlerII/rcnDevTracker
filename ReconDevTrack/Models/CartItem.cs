using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;


namespace ReconDevTrack.Models
{
    public class CartItem
    {
        [Key]
        public Guid CartItemId { get; set; }
        public Guid CartId { get; set; } = Guid.NewGuid();
        public virtual Cart Cart { get; set; }
        public virtual ShopService ShopService { get; set; }
        public int Quantity { get; set; }
        public System.DateTime DateCreated { get; set; } = DateTime.UtcNow;
    }

}

