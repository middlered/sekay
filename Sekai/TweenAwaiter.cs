// Sekai.TweenAwaiter
namespace Sekai;

class TweenAwaiter
{
    public TweenAwaiter(Tween tween, CancellationToken cancellationToken)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public TweenAwaiter GetAwaiter()
    {
        return Result();
    }

    public void GetResult()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(System.Threading.CancellationToken.ThrowIfCancellationRequested);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(System.Threading.CancellationToken.ThrowIfCancellationRequested);
    }

    public void OnCompleted(Action continuation)
    {
        TailCall(Sekai.TweenAwaiter.UnsafeOnCompleted);
    }

    public void UnsafeOnCompleted(Action continuation)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Threading.CancellationToken.Register(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    public bool get_IsCompleted()
    {
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        return Result();
    }

}
