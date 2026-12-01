// Sekai.Mysekai.ScreenLayerMysekaiPhotoSelect
namespace Sekai.Mysekai;

class ScreenLayerMysekaiPhotoSelect
{
    public ScreenLayerMysekaiPhotoSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnBootAsync(ScreenLayer.BootArgBase _)
    {
        // Async MoveNext: 972 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoSelectPresenter.SetupAsync x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiPhotoSelectPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x19 == 0) goto B6;
        Mysekai.MysekaiPhotoSelectPresenter.PlayAnimationAsync(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
