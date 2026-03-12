using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Model.Nor;
using QuanLyThuPhiChungCu.Repositories;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillAdditionalFeesController : ControllerBase
    {
        private readonly IBillAdditionalFeesRepo _billAdditionalFeesRepo;
        public BillAdditionalFeesController(IBillAdditionalFeesRepo billAdditionalFeesRepo)
        {
            _billAdditionalFeesRepo = billAdditionalFeesRepo;
        }
        [HttpGet("Getall")]
        public async Task<ActionResult<List<BillAdditionalFees>>> Getall()
        {
            var list = await _billAdditionalFeesRepo.GetListBillAdditionalFeesAsync();
            return Ok(list);
        }
        [HttpGet("GetbyID")]
        public async Task<ActionResult<BillAdditionalFees>> GetbyID(long id)
        {
            var list = await _billAdditionalFeesRepo.GetBillAdditionalFeesByIdAsync(id);
            return Ok(list);
        }
        [HttpPost]
        public async Task<ActionResult<long>> AddnewBillAdditionalFees([FromBody] BillAdditionalFees billAdditionalFees)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newId = await _billAdditionalFeesRepo.CreatePaymentAsync(billAdditionalFees);
            return CreatedAtAction(nameof(GetbyID), new { id = newId }, newId);
        }
    }
}
