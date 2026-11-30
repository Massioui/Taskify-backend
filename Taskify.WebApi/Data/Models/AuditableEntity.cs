namespace Taskify.WebApi.Data.Models;

public abstract class AuditableEntity : BaseEntity
{
    public int? CreatedBy { get; set; }
    public  DateTimeOffset CreateAt { get; set; }
    public int? LastUpdatedBy { get; set; }
    public DateTimeOffset LastUpdatedAt { get; set; }
}
