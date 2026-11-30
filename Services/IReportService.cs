using BugArena.Models;
namespace BugArena.Services;
public interface IReportService {
 Task<List<BugReport>> GetAllAsync(); Task<BugReport?> GetByIdAsync(Guid id); Task<BugReport> CreateAsync(BugReport report); Task<bool> UpdateAsync(Guid id,BugReport report); Task<bool> ChangeStatusAsync(Guid id,ReportStatus status); Task<bool> DeleteAsync(Guid id);
}
