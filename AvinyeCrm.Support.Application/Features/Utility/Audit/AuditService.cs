using System.Reflection;
using System.Text;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SystemSettings;
using MongoDB.Driver;
using Newtonsoft.Json;

namespace AvinyeCrm.Support.Application.Features.Utility.Audit;

public class AuditService(ICrMDbContext context,IClientSessionHandle session)
{
    private readonly ICrMDbContext _context = context;

    public async Task LogAuditAsync(string userId, string action, string entityId, string entityType, string oldData, string newData, string changes,SystemSessionDetail systemSessionDetail, CancellationToken cancellationToken)
    {
        var auditLog = new CrmSystemAuditLog
        {
            UserId = userId,
            Action = action,
            EntityId = entityId,
            EntityType = entityType,
            Changes = changes,
            OldData = oldData,
            NewData = newData,
            CompanyCode = systemSessionDetail.CompanyCode,
            LocationCode = systemSessionDetail.LocationCode,
            BranchCode = systemSessionDetail.BranchCode,
            NodeCode = systemSessionDetail.NodeCode,
            SessionId = systemSessionDetail.SessionId,
            FinancialYearId = systemSessionDetail.FinancialYearId,
        };

        await _context.CrmSystemAuditLog.InsertOneAsync(session,auditLog, cancellationToken: cancellationToken);
    }

    public async Task LogEntityChangesAsync<T>(string userId, string action, string entityId, T oldEntity, T newEntity,SystemSessionDetail systemSessionDetail, CancellationToken cancellationToken)
    {
        var entityType = typeof(T).Name;
        var changes = GetChanges(oldEntity, newEntity);
        var oldData = JsonConvert.SerializeObject(oldEntity);
        var newData = JsonConvert.SerializeObject(newEntity);
        await LogAuditAsync(userId, action, entityId, entityType, oldData, newData, changes,systemSessionDetail, cancellationToken);
    }

    // private string GetChanges<T>(T oldEntity, T newEntity)
    // {
    //     // Implement logic to compare oldEntity and newEntity and generate change information
    //     // Example: For demonstration purposes, this method assumes a simple comparison.
    //     // Replace with actual logic to compare each property.
    //
    //     return "Changes detected"; // Replace with actual implementation
    // }
    private string GetChanges<T>(T oldEntity, T newEntity)
    {
        if (oldEntity != null && newEntity != null)
        {
            var changes = new StringBuilder();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in properties)
            {
                var oldValue = property.GetValue(oldEntity)?.ToString() ?? "null";
                var newValue = property.GetValue(newEntity)?.ToString() ?? "null";

                if (!oldValue.Equals(newValue))
                {
                    changes.AppendLine($"{property.Name}: {oldValue} => {newValue}");
                }
            }
            return changes.ToString();
        }
        else
        {
            return "Nothing Changes";
        }
    }
}
