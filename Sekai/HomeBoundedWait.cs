// Sekai.HomeBoundedWait
namespace Sekai;

class HomeBoundedWait
{
    public static UniTask RunAndNotifyAsync(Func<CancellationToken, UniTask> work, CancellationToken ct, Action onFinished)
    {
        // Async MoveNext: 1392 bytes, 83 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Generated implementations: 2, 1404 bytes total.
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

    public static UniTask<bool> RunAsync(Func<CancellationToken, UniTask> work, float softSeconds, float hardSeconds, CancellationToken parentCt, CancellationToken ownerCt)
    {
        // Async MoveNext: 1992 bytes, 113 blocks, 41 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.HomeBoundedWait.RunAndNotifyAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 5, 2248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
