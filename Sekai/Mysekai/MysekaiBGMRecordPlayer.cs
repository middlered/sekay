// Sekai.Mysekai.MysekaiBGMRecordPlayer
namespace Sekai.Mysekai;

class MysekaiBGMRecordPlayer
{
    public MysekaiBGMRecordPlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void LoopRecord()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B9;
        _ = System.Threading.CancellationTokenSource.Token;
        Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void OnCallback(string str)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 != 0) goto B7;
        goto B8;

    B5:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x8 == 0) goto B8;

    B7:
        TailJumpIndirect(x2);

    B8:
        return;
    }

    public UniTask PlayRecordAsync(CancellationToken token)
    {
        // Async MoveNext: 1856 bytes, 109 blocks, 47 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ResetCancellationTokenSource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);
    }

    public void SetPlaying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B7;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B10;
        UnityEngine.Animator.Play(/* … */);
        System.Enum.ToString(/* … */);
        if (x19 == 0) goto B10;
        UnityEngine.Animator.Play(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(Action onPlayBgm, Action onStopBgm)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public UniTask SlideInAsync()
    {
        // Async MoveNext: 1160 bytes, 67 blocks, 28 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SlideOutAsync(CancellationToken token)
    {
        // Async MoveNext: 1856 bytes, 109 blocks, 47 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask StopRecordAsync(CancellationToken token)
    {
        // Async MoveNext: 1856 bytes, 109 blocks, 47 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.CrossFadeInFixedTimeAsync x1
        // Async call: System.Enum.ToString x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
