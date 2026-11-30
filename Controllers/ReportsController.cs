using Microsoft.AspNetCore.Mvc;
using BugArena.Models;
using BugArena.Services;
namespace BugArena.Controllers;
[ApiController][Route("api/reports")]
public class ReportsController(IReportService service):ControllerBase {
 [HttpGet] public async Task<IActionResult> Get()=>Ok(await service.GetAllAsync());
 [HttpGet("{id:guid}")] public async Task<IActionResult> GetOne(Guid id){var r=await service.GetByIdAsync(id);return r==null?NotFound():Ok(r);}
 [HttpPost] public async Task<IActionResult> Create(BugReport r){try{var created=await service.CreateAsync(r);return CreatedAtAction(nameof(GetOne),new{id=created.Id},created);}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id,BugReport r){try{return await service.UpdateAsync(id,r)?NoContent():NotFound();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpPut("{id:guid}/status")] public async Task<IActionResult> Status(Guid id,StatusInput input){try{return await service.ChangeStatusAsync(id,input.Status)?NoContent():NotFound();}catch(ArgumentException e){return BadRequest(new{message=e.Message});}}
 [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id)=>await service.DeleteAsync(id)?NoContent():NotFound();
}
