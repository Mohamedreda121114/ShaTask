using Microsoft.AspNetCore.Mvc;
using ShaTask.Models;
using ShaTask.repo;

namespace ShaTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceRepository _repository;

        public InvoiceController(IInvoiceRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _repository.GetAllAsync();
            return Ok(invoices);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var invoice = await _repository.GetByIdAsync(id);
            if (invoice == null)
                return NotFound();

            return Ok(invoice);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InvoiceHeader invoice)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _repository.AddAsync(invoice);
            return CreatedAtAction(nameof(GetById), new { id = result.ID }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] InvoiceHeader updatedInvoice)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            // تعديل القيم المطلوبة فقط
            if (!string.IsNullOrWhiteSpace(updatedInvoice.CustomerName))
                existing.CustomerName = updatedInvoice.CustomerName;

            if (updatedInvoice.InvoiceDate != default)
                existing.InvoiceDate = updatedInvoice.InvoiceDate;

            if (updatedInvoice.BranchID != 0)
                existing.BranchID = updatedInvoice.BranchID;

            if (updatedInvoice.CashierID != 0)
                existing.CashierID = updatedInvoice.CashierID;

            if (updatedInvoice.InvoiceDetails?.Any() == true)
                existing.InvoiceDetails = updatedInvoice.InvoiceDetails;

            await _repository.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
