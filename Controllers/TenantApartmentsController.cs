using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyThuPhiChungCu.Repositories;

namespace QuanLyThuPhiChungCu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantApartmentsController : ControllerBase
    {
        private readonly ITenantApartmentsRepo _tenantApartmentsRepo;
        public TenantApartmentsController(ITenantApartmentsRepo tenantApartmentsRepo)
        {
            _tenantApartmentsRepo = tenantApartmentsRepo;
        }
        /// <summary>
        /// Lấy danh sách tất cả các TenantApartments
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Model.Nor.TenantApartments>>> GetAllTenantApartments()
        {
            var tenants = await _tenantApartmentsRepo.GetAllTenantApartmentsRepoAsync();
            return Ok(tenants);
        }

        /// <summary>
        /// Lấy thông tin TenantApartment theo ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Model.Nor.TenantApartments>> GetTenantApartmentById(long id)
        {
            var tenant = await _tenantApartmentsRepo.GetTenantApartmentsByIdAsync(id);
            if (tenant == null)
            {
                return NotFound("Không tìm thấy TenantApartment");
            }
            return Ok(tenant);
        }

        /// <summary>
        /// Tạo TenantApartment mới
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<long>> CreateTenantApartment([FromBody] Model.Nor.TenantApartments tenant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var newId = await _tenantApartmentsRepo.CreateTenantApartmentsRepoAsync(tenant);
            return CreatedAtAction(nameof(GetTenantApartmentById), new { id = newId }, newId);
        }

        /// <summary>
        /// Cập nhật thông tin TenantApartment
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTenantApartment(long id, [FromBody] Model.Nor.TenantApartments tenant)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = await _tenantApartmentsRepo.GetTenantApartmentsByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy TenantApartment");
            }
            var result = await _tenantApartmentsRepo.UpdateTenantApartmentsRepoAsync(tenant, id);
            if (result > 0)
            {
                return Ok("Cập nhật thành công");
            }
            return BadRequest("Cập nhật thất bại");
        }

        /// <summary>
        /// Xóa TenantApartment
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTenantApartment(long id)
        {
            var existing = await _tenantApartmentsRepo.GetTenantApartmentsByIdAsync(id);
            if (existing == null)
            {
                return NotFound("Không tìm thấy TenantApartment");
            }
            var result = await _tenantApartmentsRepo.DeleteTenantApartmentsRepoAsync(id);
            if (result > 0)
            {
                return Ok("Xóa thành công");
            }
            return BadRequest("Xóa thất bại");
        }
        [HttpPut("TenantApartments/update_by2id")]
        public async Task<ActionResult> UpdateTenantApartmentsby2id(int userId,int departID,int departIDud)
        {
            var affectedrow = await _tenantApartmentsRepo.UpdateTenantApartmentsby2id(userId, departID, departIDud);
            if (affectedrow > 0)
            {
                return Ok("Update thành côg");
            }
            return BadRequest("Update thất bại");
        }
    }
}
