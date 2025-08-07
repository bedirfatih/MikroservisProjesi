using Dapr;
using Microsoft.AspNetCore.Mvc;
using BService.Models;
using BService.Data;
using MongoDB.Driver; 

namespace BService.Controllers
{
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly MongoDbContext _mongoContext;

        public OrderController(MongoDbContext mongoContext)
        {
            _mongoContext = mongoContext;
        }

        
        [Topic("rabbitmq-pubsub", "orders")]
        [HttpPost("orders")]
        public async Task<IActionResult> HandleOrder([FromBody] Order order)
        {
            Console.WriteLine($"[BService] Sipariş alındı: {order.UrunAdi} – Adet: {order.Adet}");

            await _mongoContext.Orders.InsertOneAsync(order);
            Console.WriteLine("[BService] Sipariş MongoDB'ye kaydedildi.");

            return Ok(new { mesaj = "Sipariş alındı, işlendi ve MongoDB'ye kaydedildi." });
        }

        
        [HttpGet("orders")]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _mongoContext.Orders.Find(_ => true).ToListAsync();

            Console.WriteLine($"[BService] Toplam {orders.Count} sipariş MongoDB'den çekildi.");

            return Ok(orders);
        }
    }
}
