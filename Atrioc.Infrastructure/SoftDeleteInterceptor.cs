using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Atrioc.Infrastructure;

public sealed class SoftDeleteInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context != null)
        {
            HandleSoftDelete(eventData.Context);
        }
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context != null)
        {
            HandleSoftDelete(eventData.Context);
        }
        return base.SavingChanges(eventData, result);
    }

    private static void HandleSoftDelete(DbContext context)
    {
        IEnumerable<EntityEntry<BaseEntity>> entries =
            context
                .ChangeTracker
                .Entries<BaseEntity>()
                .Where(e => e.State == EntityState.Deleted);

        var now = DateTimeOffset.UtcNow;
        foreach (EntityEntry<BaseEntity> softDeletable in entries)
        {
            softDeletable.State = EntityState.Modified;
            softDeletable.Entity.DeletedAt = now;
        }
    }
}
