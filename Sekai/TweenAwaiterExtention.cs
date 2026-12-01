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
        // Async MoveNext: 1076 bytes, 59 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
