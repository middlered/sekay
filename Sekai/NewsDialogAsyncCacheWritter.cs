// Sekai.NewsDialogAsyncCacheWritter
namespace Sekai;

class NewsDialogAsyncCacheWritter
{
    public NewsDialogAsyncCacheWritter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void Write(ReadHistoryData readHistory)
    {
        // Async MoveNext: 1304 bytes, 71 blocks, 28 conditional branches.
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTask WriteProcess(ReadHistoryData readHistory, CancellationToken token)
    {
        // Async MoveNext: 1284 bytes, 75 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ImageCache.ImageDownloaderManager.SaveCacheAsync x1
        // Async call: Sekai.ReadHistoryData.SaveToStorage x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
