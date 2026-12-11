// Sekai.Scripts.Common.LifetimeCancellationScope
namespace Sekai.Scripts.Common;

class LifetimeCancellationScope
{
    public LifetimeCancellationScope()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if (x19 == 0) goto B3;
        UnresolvedCall();
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;

    B2:
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        if (x19 != 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask RunAsync(Func<CancellationToken, UniTask> asyncTask, CancellationToken token)
    {
        // Async MoveNext: 2000 bytes, 124 blocks, 49 conditional branches.
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 2012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
