using BugArena.Models;
using BugArena.Repositories;
namespace BugArena.Services;
public class ReportService(IReportRepository repository) : IReportService {
 private readonly SemaphoreSlim gate=new(1,1);
 private static void Validate(BugReport r){if(string.IsNullOrWhiteSpace(r.Title)||string.IsNullOrWhiteSpace(r.Description)||string.IsNullOrWhiteSpace(r.AuthorName)||string.IsNullOrWhiteSpace(r.Game))throw new ArgumentException("Заполните название, описание, автора и игру.");if(!new[]{"Low","Normal","High","Critical"}.Contains(r.Priority))throw new ArgumentException("Некорректный приоритет.");}
 public Task<List<BugReport>> GetAllAsync()=>repository.GetAllAsync();
 public Task<BugReport?> GetByIdAsync(Guid id)=>repository.GetByIdAsync(id);
 public async Task<BugReport> CreateAsync(BugReport r){Validate(r);r.Id=Guid.NewGuid();r.CreatedAt=DateTime.UtcNow;r.ChangeStatus(ReportStatus.New);await repository.AddAsync(r);return r;}
 public async Task<bool> UpdateAsync(Guid id,BugReport r){Validate(r);await gate.WaitAsync();try{var old=await repository.GetByIdAsync(id);if(old==null)return false;r.Id=id;r.CreatedAt=old.CreatedAt;r.ChangeStatus(old.Status);return await repository.UpdateAsync(r);}finally{gate.Release();}}
 public async Task<bool> ChangeStatusAsync(Guid id,ReportStatus status){await gate.WaitAsync();try{var r=await repository.GetByIdAsync(id);if(r==null)return false;r.ChangeStatus(status);return await repository.UpdateAsync(r);}finally{gate.Release();}}
 public Task<bool> DeleteAsync(Guid id)=>repository.DeleteAsync(id);
}
