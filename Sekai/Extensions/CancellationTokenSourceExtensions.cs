// Sekai.Extensions.CancellationTokenSourceExtensions
namespace Sekai.Extensions;

class CancellationTokenSourceExtensions
{
    public static bool IsSafeToUse(CancellationTokenSource self)
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;

    B2:
        return Result();
    }

    public static void SafeCancel(CancellationTokenSource self)
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        TailCall(System.Threading.CancellationTokenSource.Cancel);
    }

    public static void SafeCreate(ref CancellationTokenSource self)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B5:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);
    }

    public static void SafeDispose(ref CancellationTokenSource self)
    {
        if (x20 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B3:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public static void SafeDisposeNotAssignNull(ref CancellationTokenSource self)
    {
        if (x20 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B5:
        return;
    }

}
