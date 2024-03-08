using NSwag.Annotations;
using ReconDevTrack.Extentions;
using System.ComponentModel.DataAnnotations;

namespace ReconDevTrack.Models
{
    public class ShopService
    {
        [Key]
        [OpenApiIgnore]
        public Guid ShopServiceId { get; set; } = Guid.NewGuid();
        public string ServiceName { get; set; }
        public ProjectEnums.ServiceType ServiceType { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Photo { get; set; }
    }

}
