using Dapr.Client;
using Microsoft.AspNetCore.Mvc;
using AService.Models;

namespace AService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly DaprClient _daprClient;

        private const string PUBSUB_NAME = "rabbitmq-pubsub"; 
        private const string TOPIC_NAME = "orders";           

        public OrderController(DaprClient daprClient)
        {
            _daprClient = daprClient;
        }

        [HttpPost]
        public async Task<IActionResult> PostOrder([FromBody] Order order)
        {
            await _daprClient.PublishEventAsync(PUBSUB_NAME, TOPIC_NAME, order);
            Console.WriteLine($"[AService] Sipariş gönderildi: {order.UrunAdi} – Adet: {order.Adet}");
            return Ok(new { mesaj = "Sipariş başarıyla gönderildi." });
        }
    }
}
