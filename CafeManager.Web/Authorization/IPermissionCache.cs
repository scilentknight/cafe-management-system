using Microsoft.Extensions.Primitives;

namespace CafeManager.Web.Authorization;

/// <summary>
/// Provides a shared cache-invalidation token for cached permission lookups.
/// Any write that changes role/permission/user-role assignments calls
/// Invalidate(), which evicts every cached permission entry for every user.
/// Simpler and safer than per-user invalidation bookkeeping, and cheap since
/// RBAC admin writes are infrequent compared to permission checks.
/// </summary>
public interface IPermissionCache
{
    IChangeToken GetChangeToken();
    void Invalidate();
}

public class PermissionCache : IPermissionCache
{
    private CancellationTokenSource _cts = new();

    public IChangeToken GetChangeToken() => new CancellationChangeToken(_cts.Token);

    public void Invalidate()
    {
        var previous = Interlocked.Exchange(ref _cts, new CancellationTokenSource());
        previous.Cancel();
        previous.Dispose();
    }
}
