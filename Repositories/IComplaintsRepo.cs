using QuanLyThuPhiChungCu.Model.DTOs;
using QuanLyThuPhiChungCu.Model.Nor;

namespace QuanLyThuPhiChungCu.Repositories
{
    public interface IComplaintsRepo
    {
        Task<int> GetComplaintCountAsync();
        Task<IEnumerable<Complaints>> GetAllComplaintsAsync();
        
        // CRUD Methods
        Task<Complaints?> GetComplaintByIdAsync(long id);
        Task<long> CreateComplaintAsync(Complaints complaint);
        Task<int> UpdateComplaintAsync(Complaints complaint, long id);
        Task<int> DeleteComplaintAsync(long id);
        Task<IEnumerable<Complaints>> GetListComplaintByIdAsync(long id);
        Task<IEnumerable<DetailComplaints>> AdminGetListComplaint();
    }
}
