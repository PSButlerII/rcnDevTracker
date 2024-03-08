using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReconDevTrack.Data;
using ReconDevTrack.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ReconDevTrack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShopServicesController : ControllerBase
    {
        private readonly ReconDevTrackDbContext _context;

        public ShopServicesController(ReconDevTrackDbContext context)
        {
            _context = context;
        }


        // GET: api/<ShopServicesController>
        [HttpGet]
        public IActionResult GetAllProduct()
        {
            var ShopService = _context.ShopServices;
            return Ok(ShopService);
        }

        // GET api/<ShopServicesController>/5
        [HttpGet("{id}")]
        public IActionResult GetShopServiceById(Guid id)
        {
            var ShopService = _context.ShopServices.Find(id);
            if (ShopService == null)
            {
                return NotFound();
            }
            return Ok(ShopService);
        }

        // post or "add" new ShopService to database TESTED
        [HttpPost, Authorize]
        public IActionResult Post([FromBody] List<ShopService> services)
        {
            if (services.Count == 1)
            {
                _context.ShopServices.Add(services[0]);
            }
            else
            {
                _context.ShopServices.AddRange(services);
            }

            _context.SaveChanges();
            return StatusCode(201, services);
        }


        // update ShopServices by id TESTED
        // PUT api/<ShopServicesController>/5
        [HttpPut("{id}"), Authorize]
        public IActionResult Put(Guid id, [FromBody] ShopService value)
        {
            var existingShopService = _context.ShopServices.Find(id);

            if (existingShopService == null)
            {
                return NotFound();
            }

            existingShopService.Price = value.Price;
            existingShopService.ServiceName = value.ServiceName;
            existingShopService.Description = value.Description;
            existingShopService.ServiceType = value.ServiceType;
            // Assign other properties as needed here...

            _context.ShopServices.Update(existingShopService);
            _context.SaveChanges();

            return Ok(existingShopService);
        }

        // delete ShopServices by id TESTED 
        [HttpDelete("{id}")]
        public IActionResult Remove(int id)
        {
            var ShopService = _context.ShopServices.Find(id);
            _context.ShopServices.Remove(ShopService);
            _context.SaveChanges();
            return Ok(ShopService);
        }
    }
}
