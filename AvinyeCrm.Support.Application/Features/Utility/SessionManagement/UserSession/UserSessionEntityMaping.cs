using System.Reflection;
using AutoMapper;
using AvinyeCrm.Support.Application.Shared.Interface;
using AvinyeCrm.Support.Domain.Dto.SystemSettings;
using AvinyeCrm.Support.Domain.Entity.SystemManagement;
using MongoDB.Driver;

namespace AvinyeCrm.Support.Application.Features.Utility.SessionManagement.UserSession;
public class UserSessionEntityMapping
{
   private static TEntity MapRequestToEntity<TRequest, TEntity>(TRequest request, SystemSessionDetail sessionDetails, IMapper mapper)
    where TEntity : class, new()
{
    var entity = mapper.Map<TEntity>(request);

    var entityProperties = typeof(TEntity).GetProperties();

    SetPropertyIfExists(entity, entityProperties, nameof(sessionDetails.BranchCode), sessionDetails.BranchCode);
    SetPropertyIfExists(entity, entityProperties, nameof(sessionDetails.LocationCode), sessionDetails.LocationCode);
    SetPropertyIfExists(entity, entityProperties, nameof(sessionDetails.NodeCode), sessionDetails.NodeCode);
    SetPropertyIfExists(entity, entityProperties, nameof(sessionDetails.UserId), sessionDetails.UserId);
    SetPropertyIfExists(entity, entityProperties, nameof(sessionDetails.SessionId), sessionDetails.SessionId);

    return entity;
}

private static void SetPropertyIfExists<TEntity>(TEntity entity, PropertyInfo[] entityProperties, string propertyName, object value)
{
    var property = entityProperties.FirstOrDefault(p => p.Name == propertyName);
    if (property != null && property.CanWrite)
    {
        property.SetValue(entity, value);
    }
}
}
