namespace DependencyInjectionSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpPost("Order")]
        public IActionResult Order([FromBody] SalRequest request)
        {
            var response = _saleService.Order(request);
            return Ok(response);
        }
    }
}
