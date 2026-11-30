// Sekai.Extensions.UIParticleExtensions
namespace Sekai.Extensions;

class UIParticleExtensions
{
    public static UniTask<bool> PlayAsync(UIParticle self, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1132 bytes, 49 blocks, 15 conditional branches.
        // Async call: Coffee.UIExtensions.UIParticle.Play x1
        // Async call: Cysharp.Threading.Tasks.EnumerableAsyncExtensions.Select<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Generated implementations: 4, 1528 bytes total.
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
        return Result();
    }

}
