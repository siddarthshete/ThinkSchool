namespace OrderApi.Models;

public class AuditLog
{
    public int Id { get; set; }
    public string Message { get; set; } = "";
    public DateTime LoggedAt { get; set; }
}