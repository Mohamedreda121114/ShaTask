using Microsoft.AspNetCore.Mvc;
using ShaTask.DTOs;
using ShaTask.repo;

namespace ShaTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CashierController : ControllerBase
    {
        private readonly ICashierRepository _repository;

        public CashierController(ICashierRepository repository)
        {
            _repository = repository;
        }

        // GET: api/Cashier
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cashiers = await _repository.GetAllAsync();
            return Ok(cashiers);
        }

        // GET: api/Cashier/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cashier = await _repository.GetByIdAsync(id);
            if (cashier == null)
                return NotFound("الكاشير غير موجود");

            return Ok(cashier);
        }

        // POST: api/Cashier
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CashierDto dto)
        {
            try
            {
                await _repository.AddAsync(dto);
                return Ok("تمت إضافة الكاشير بنجاح");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Cashier
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CashierDto dto)
        {
            try
            {
                await _repository.UpdateAsync(dto);
                return Ok("تم تعديل بيانات الكاشير");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Cashier/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return Ok("تم حذف الكاشير");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
