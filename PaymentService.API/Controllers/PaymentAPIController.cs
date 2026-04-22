using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Services;

namespace PaymentService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentAPIController : ControllerBase
    {
        PaymentServices svr;

        public PaymentAPIController(PaymentServices pscr)
        {
            this.svr = pscr;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
           return Ok(await this.svr.GetAll());
        }
       
    }
}
