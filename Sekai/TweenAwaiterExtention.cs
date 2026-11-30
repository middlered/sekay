// Sekai.TweenAwaiterExtention
namespace Sekai;

class TweenAwaiterExtention
{
    public static TweenAwaiter ToAwaiter(Tween self, CancellationToken cancellationToken)
    {
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ToUniTask(TweenAwaiter awaiter, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1120 bytes, 62 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1144 bytes total.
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
