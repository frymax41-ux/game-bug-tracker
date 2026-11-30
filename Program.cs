using BugArena.Models;
using BugArena.Repositories;
using BugArena.Services;
using System.Text.Json.Serialization;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddJsonOptions(o=>o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IReportRepository>(new JsonReportRepository(Path.Combine(builder.Environment.ContentRootPath,"Data","reports.json")));
builder.Services.AddSingleton<IReportService,ReportService>();
var app=builder.Build();
if(args.Contains("--demo")){var r=new BugReport{Title="Провал сквозь карту",Description="Персонаж падает за пределы арены",AuthorName="QA Tester",Game="Neon Arena",Priority="Critical"};r.ChangeStatus(ReportStatus.InProgress);Console.WriteLine($"{r.Title}: {r.Status} / {r.Id}");return;}
app.UseSwagger();app.UseSwaggerUI();app.UseDefaultFiles();app.UseStaticFiles();app.MapControllers();app.Run();
