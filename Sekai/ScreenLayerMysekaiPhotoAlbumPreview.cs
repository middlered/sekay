// Sekai.ScreenLayerMysekaiPhotoAlbumPreview
namespace Sekai;

class ScreenLayerMysekaiPhotoAlbumPreview
{
    public ScreenLayerMysekaiPhotoAlbumPreview()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.HideMysekaiMultiplayUI(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnBootAsync(ScreenLayer.BootArgBase bootArgBase)
    {
        // Async MoveNext: 1464 bytes, 91 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPreview.Hide x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPreview.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumPreview.Show x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: System.ArgumentException..ctor x1
        // Generated implementations: 2, 1476 bytes total.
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
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
