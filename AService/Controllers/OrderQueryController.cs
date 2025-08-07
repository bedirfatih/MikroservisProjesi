using Microsoft.AspNetCore.Mvc;

namespace AService.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OrderQueryController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrderQueryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("get-orders")]
        public async Task<IActionResult> GetOrdersFromBService()
        {
            var client = _httpClientFactory.CreateClient();
            try
            {
                var response = await client.GetAsync("http://localhost:5046/orders");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("[AService] BService'ten gelen siparişler: " + content);
                    return Ok(content);
                }
                else
                {
                    return StatusCode((int)response.StatusCode, "BService'ten veri alınamadı.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Hata oluştu: {ex.Message}");
            }
        }
    }
}
