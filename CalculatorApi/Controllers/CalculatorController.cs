using CalculatorApi.Models;
using CalculatorApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalculatorApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalculatorController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CalculatorController(AppDbContext context)
        {
            _context = context;
        }


        [HttpPost("calculate")]
        public async Task<ActionResult<int>> Calculate(CalcRequest request)
        {
            var result = request.A * request.B;
            var calculation = new Calculation
            {
                A = request.A,
                B = request.B,
                Result = result,
                CreatedAt = DateTime.Now
            };
            await _context.Calculations.AddAsync(calculation);
            await _context.SaveChangesAsync();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<Calculation>>> GetAll()
        {
            return await _context.Calculations.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Calculation>> GetById(int id)
        {
            var calculation = await _context.Calculations.FindAsync(id);
            if (calculation == null)
                return NotFound($"Запись с ID {id} не найдена");

            return Ok(calculation);
        }

        [HttpGet("multiply/{a}/{b}")]
        public async Task<ActionResult<int>> MultiplyFromUrl(int a, int b)
        {
            var result = a * b;
            var calculation = new Calculation
            {
                A = a,
                B = b,
                Result = result,
                CreatedAt = DateTime.Now
            };
            await _context.Calculations.AddAsync(calculation);
            await _context.SaveChangesAsync();
            return Ok(result);
        }

        [HttpPost("calculate-full")]
        public async Task<IActionResult> CalculateFull(CalcRequest request)
        {
            var result = request.A * request.B;
            var calculation = new Calculation
            {
                A = request.A,
                B = request.B,
                Result = result,
                CreatedAt = DateTime.Now
            };
            await _context.Calculations.AddAsync(calculation);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                A = request.A,
                B = request.B,
                Result = result,
                Operation = "Умножение",
                CreatedAt = DateTime.Now
            });
        }

        [HttpGet("calc-route/{a}/{b}")]
        public IActionResult CalculateFromRoute(int a, int b)
        {
            var result = a * b;
            return Ok(new
            {
                A = a,
                B = b,
                Result = result,
                Operation = "Умножение",
                Source = "Из маршрута (Route)"
            });
        }

        [HttpGet("calc-query")]
        public IActionResult CalculateFromQuery([FromQuery] int a, [FromQuery] int b)
        {
            var result = a * b;
            return Ok(new
            {
                A = a,
                B = b,
                Result = result,
                Operation = "Умножение",
                Source = "Из query-параметров"
            });
        }

        [HttpGet("dto/{id}")]
        public async Task<ActionResult<CalculationDto>> GetDto(int id)
        {
            var calc = await _context.Calculations.FindAsync(id);
            if (calc == null) return NotFound();

            var dto = new CalculationDto
            {
                A = calc.A,
                B = calc.B,
                Result = calc.Result,
                Operation = "Умножение"
            };
            return Ok(dto);
        }

        [HttpGet("dto-list")]
        public async Task<ActionResult<List<CalculationDto>>> GetDtoList()
        {
            var list = await _context.Calculations
                .Select(c => new CalculationDto
                {
                    A = c.A,
                    B = c.B,
                    Result = c.Result,
                    Operation = "Умножение"
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("filter")]
        public async Task<ActionResult<List<CalculationDto>>> Filter(
            [FromQuery] int? minResult,
            [FromQuery] int? maxResult,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var query = _context.Calculations.AsQueryable();
            if (minResult.HasValue) query = query.Where(c => c.Result >= minResult.Value);
            if (maxResult.HasValue) query = query.Where(c => c.Result <= maxResult.Value);
            if (fromDate.HasValue) query = query.Where(c => c.CreatedAt >= fromDate.Value);
            if (toDate.HasValue) query = query.Where(c => c.CreatedAt <= toDate.Value);

            var list = await query
                .Select(c => new CalculationDto
                {
                    A = c.A,
                    B = c.B,
                    Result = c.Result,
                    Operation = "Умножение"
                })
                .ToListAsync();
            return Ok(list);
        }


        [HttpPost]
        public async Task<ActionResult<Calculation>> Create(CreateCalculationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = dto.A * dto.B;

            var calculation = new Calculation
            {
                A = dto.A,
                B = dto.B,
                Result = result,
                CreatedAt = DateTime.Now
            };

            await _context.Calculations.AddAsync(calculation);
            await _context.SaveChangesAsync();


            return CreatedAtAction(
                nameof(GetById),           
                new { id = calculation.Id }, 
                calculation                 
            );
        }


        [HttpPost("create-dto")]
        public async Task<ActionResult<CalculationDto>> CreateWithDto(CreateCalculationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = dto.A * dto.B;
            var calculation = new Calculation
            {
                A = dto.A,
                B = dto.B,
                Result = result,
                CreatedAt = DateTime.Now
            };

            await _context.Calculations.AddAsync(calculation);
            await _context.SaveChangesAsync();

            // Создаем DTO для ответа
            var calculationDto = new CalculationDto
            {
                A = calculation.A,
                B = calculation.B,
                Result = calculation.Result,
                Operation = "Умножение"
            };

            return CreatedAtAction(
                nameof(GetDto),            
                new { id = calculation.Id },
                calculationDto
            );
        }


        [HttpPost("bulk")]
        public async Task<ActionResult<List<Calculation>>> CreateBulk(List<CreateCalculationDto> dtos)
        {
            if (dtos == null || dtos.Count == 0)
            {
                return BadRequest("Список не может быть пустым");
            }

            var calculations = new List<Calculation>();

            foreach (var dto in dtos)
            {
                var result = dto.A * dto.B;
                var calculation = new Calculation
                {
                    A = dto.A,
                    B = dto.B,
                    Result = result,
                    CreatedAt = DateTime.Now
                };
                calculations.Add(calculation);
            }

            await _context.Calculations.AddRangeAsync(calculations);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), calculations);
        }
    }
}