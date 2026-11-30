using System.Text.Json;
using System.Text.Json.Serialization;
using BugArena.Models;
namespace BugArena.Repositories;
public class JsonReportRepository : IReportRepository {
 private readonly string path;
 private readonly SemaphoreSlim gate = new(1,1);
 private readonly JsonSerializerOptions options = new(JsonSerializerDefaults.Web) { WriteIndented=true, Converters={new JsonStringEnumConverter()} };
 public JsonReportRepository(string path) {this.path=path; Directory.CreateDirectory(Path.GetDirectoryName(path)!);}
 private async Task<List<BugReport>> Read() { if(!File.Exists(path)) return new(); return JsonSerializer.Deserialize<List<BugReport>>(await File.ReadAllTextAsync(path),options) ?? new(); }
 private async Task Save(List<BugReport> items) { await File.WriteAllTextAsync(path+".tmp",JsonSerializer.Serialize(items,options)); File.Move(path+".tmp",path,true); }
 public async Task<List<BugReport>> GetAllAsync(){await gate.WaitAsync();try{return await Read();}finally{gate.Release();}}
 public async Task<BugReport?> GetByIdAsync(Guid id)=>(await GetAllAsync()).Find(x=>x.Id==id);
 private async Task<bool> Mutate(Func<List<BugReport>,bool> action){await gate.WaitAsync();try{var items=await Read();if(!action(items))return false;await Save(items);return true;}finally{gate.Release();}}
 public async Task AddAsync(BugReport r){await Mutate(items=>{items.Add(r);return true;});}
 public Task<bool> UpdateAsync(BugReport r)=>Mutate(items=>{var i=items.FindIndex(x=>x.Id==r.Id);if(i<0)return false;items[i]=r;return true;});
 public Task<bool> DeleteAsync(Guid id)=>Mutate(items=>items.RemoveAll(x=>x.Id==id)>0);
}
