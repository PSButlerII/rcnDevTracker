using System;
using System.Collections.Generic;
using ReconDevTrack.Data;
using ReconDevTrack.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace ReconDevTrack.Services
{
    public class ShopServicesService:Controller
    {
        private readonly ReconDevTrackDbContext _context;

        public ShopServicesService(ReconDevTrackDbContext context)
        {
            _context = context;
        }

        public IActionResult GetAllProduct()
        {
            List<ShopService> services = new List<ShopService>();
            services = _context.ShopServices.ToList();
            return View("../ShopServices/Index", services);
        }

        public ShopService GetShopServiceById(Guid id)
        {
            return _context.ShopServices.Find(id);
        }

        public List<ShopService> Post(List<ShopService> services)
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
            return services;
        }

        public ShopService Put(Guid id, ShopService value)
        {
            var existingShopService = _context.ShopServices.Find(id);

            if (existingShopService == null)
            {
                return null;
            }

            existingShopService.Price = value.Price;
            existingShopService.ServiceName = value.ServiceName;
            existingShopService.Description = value.Description;
            existingShopService.ServiceType = value.ServiceType;
            // Assign other properties as needed here...

            _context.ShopServices.Update(existingShopService);
            _context.SaveChanges();

            return existingShopService;
        }

        public ShopService Remove(int id)
        {
            var ShopService = _context.ShopServices.Find(id);
            _context.ShopServices.Remove(ShopService);
            _context.SaveChanges();
            return ShopService;
        }
       
    }
}
