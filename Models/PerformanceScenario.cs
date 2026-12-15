namespace SauceDemo.Exam.De10.Models;

public class PerformanceScenario
{
    public string CaseName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Action { get; set; } = "Login";
    public string SortValue { get; set; } = string.Empty;
    public double MaxAllowedSeconds { get; set; } = 15;

    public override string ToString() => $"{CaseName} ({Username} - {Action})";
}
