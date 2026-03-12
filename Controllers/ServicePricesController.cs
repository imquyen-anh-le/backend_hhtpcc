using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicePricesController : ControllerBase
    {
        private readonly IServicePricesRepo _servicePricesRepo;

        public ServicePricesController(IServicePricesRepo servicePricesRepo)
        {
            _servicePricesRepo = servicePricesRepo;
        }

        /// <summary>
        /// Lấy danh sách tất cả các giá dịch vụ
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServicePrices>>> GetAllServicePrices()
        {
            var prices = await _servicePricesRepo.GetAllServicePricesAsync();
            return Ok(prices);
        }

        /// <summary>
        /// Lấy thông tin giá dịch vụ theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ServicePrices>> GetServicePriceById(long id)
        {
            var price = await _servicePricesRepo.GetServicePriceByIdAsync(id);
            if (price == null)
            {
                return NotFound("Không tìm thấy giá dịch vụ");
            }
            return Ok(price);
        }

        /// <summary>
        /// Tạo giá dịch vụ mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateServicePrice([FromBody] ServicePrices price)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newId = await _servicePricesRepo.CreateServicePriceAsync(price);
            return CreatedAtAction(nameof(GetServicePriceById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin giá dịch vụ
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateServicePrice(long id, [FromBody] ServicePrices price)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _servicePricesRepo.GetServicePriceByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy giá dịch vụ");
            }
            var result = await _servicePricesRepo.UpdateServicePriceAsync(price, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa giá dịch vụ
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteServicePrice(long id)
        {
            var existing = await _servicePricesRepo.GetServicePriceByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy giá dịch vụ");
            }
            var result = await _servicePricesRepo.DeleteServicePriceAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
    }
}
