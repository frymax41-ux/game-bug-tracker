using BugArena.Models;
namespace BugArena.Repositories;
public interface IReportRepository {
 Task<List<BugReport>> GetAllAsync();
 Task<BugReport?> GetByIdAsync(Guid id);
 Task AddAsync(BugReport report);
 Task<bool> UpdateAsync(BugReport report);
 Task<bool> DeleteAsync(Guid id);
}
