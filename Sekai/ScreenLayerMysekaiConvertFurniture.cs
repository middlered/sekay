// Sekai.ScreenLayerMysekaiConvertFurniture
namespace Sekai;

class ScreenLayerMysekaiConvertFurniture
{
    public ScreenLayerMysekaiConvertFurniture()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void BootProcess(ScreenLayer.BootArgBase _)
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiConvertFurniturePresenter.Initialize(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.MysekaiConvertFurniturePresenter.LoadAssetBundle(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B3:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiConvertFurniturePresenter.Initialize(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.MysekaiConvertFurniturePresenter.LoadAssetBundle(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B3:
        UnresolvedCall();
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
        TailCall(Sekai.Mysekai.MysekaiConvertFurniturePresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.MysekaiConvertFurniturePresenter.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B5:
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
