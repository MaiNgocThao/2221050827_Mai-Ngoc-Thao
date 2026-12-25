namespace BaithiMVC.ViewModels;

public class DashboardViewModel
{
    public int StudentCount { get; set; }
    public int ExamSessionCount { get; set; }
    public int ResultCount { get; set; }
    public int PassedCount { get; set; }
    public decimal? MinimumScore { get; set; }
    public List<ExamSummary> RecentExams { get; set; } = new();
    public List<RecentResult> RecentResults { get; set; } = new();
}

public class ExamSummary
{
    public string Name { get; set; } = "";
    public string Language { get; set; } = "";
    public DateTime Date { get; set; }
    public int Results { get; set; }
}

public class RecentResult
{
    public string StudentCode { get; set; } = "";
    public string StudentName { get; set; } = "";
    public string ExamName { get; set; } = "";
    public decimal Score { get; set; }
}
