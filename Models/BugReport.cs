using System.Text.Json.Serialization;
namespace BugArena.Models;
public enum ReportStatus { New, InProgress, Done, Cancelled }
public class BugReport {
 public Guid Id {get;set;} = Guid.NewGuid();
 public string Title {get;set;} = "";
 public string Description {get;set;} = "";
 public string AuthorName {get;set;} = "";
 public string Game {get;set;} = "";
 public string Platform {get;set;} = "PC";
 public string Build {get;set;} = "";
 public string Steps {get;set;} = "";
 public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
 [JsonInclude] public ReportStatus Status {get;private set;} = ReportStatus.New;
 public string Priority {get;set;} = "Normal";
 public void ChangeStatus(ReportStatus status) { if(!Enum.IsDefined(status)) throw new ArgumentException("Недопустимый статус"); Status=status; }
}
public record StatusInput(ReportStatus Status);
