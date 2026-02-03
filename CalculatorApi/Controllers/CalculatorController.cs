using CalculatorApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CalculatorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        [HttpPost("multiply")]
        public double Multiply(CalcRequest request)
        {
            return request.A * request.B;
        }
    }
}