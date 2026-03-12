using Dapper;
using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public class ComplaintsRepo : BaseRepo,IComplaintsRepo
    {
        public ComplaintsRepo(IConfiguration configuration) : base(configuration)
        {
        }
        public async Task<int> GetComplaintCountAsync()
        {
            using var con = Getconnection();
            string query = "SELECT COUNT(*) FROM Complaints";
            var count = await con.QuerySingleAsync<int>(query);
            return count;
        }

        public async Task<IEnumerable<Complaints>> GetAllComplaintsAsync()
        {
            return await GetAllAsync<Complaints>();
        }
        public async Task<IEnumerable<Complaints>> GetListComplaintByIdAsync(long id)
        {
            using var con = Getconnection();
            string query = $@"SELECT * FROM Complaints where UserId = {id}";
            var listcp = await con.QueryAsync<Complaints>(query);
            return listcp;
        }
        public async Task<IEnumerable<DetailComplaints>> AdminGetListComplaint()
        {
            using var con = Getconnection();
            string query = $@"select c.*,u.Username,u.Phone from Complaints as c 
								join Users as u
								on u.UserId = c.UserId";
            var list = await con.QueryAsync<DetailComplaints>(query);
            return list; 
        }
        public async Task<Complaints?> GetComplaintByIdAsync(long id)
        {
            return await GetByIDAsync<Complaints>(id);
        }

        public async Task<long> CreateComplaintAsync(Complaints complaint)
        {
            return await AddnewAsync<Complaints>(complaint);
        }

        public async Task<int> UpdateComplaintAsync(Complaints complaint, long id)
        {
            return await UpdateAsync<Complaints>(complaint, id);
        }

        public async Task<int> DeleteComplaintAsync(long id)
        {
            return await DeleteAsync<Complaints>(id);
        }
    }
}
