// Sekai.Mysekai.ScreenLayerMysekaiBGMSelect
namespace Sekai.Mysekai;

class ScreenLayerMysekaiBGMSelect
{
    public ScreenLayerMysekaiBGMSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void BootProcess(ScreenLayerMysekaiBGMSelectBootData bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.BGMSelectPresenter>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B5:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        Mysekai.MysekaiBGMPlayerView.LoadAssetBundle(/* … */);
        if (x21 == 0) goto B26;
        if (x22 == 0) goto B26;
        Mysekai.MysekaiRecordSettingDataList.GetOrCreateSettingDataList(/* … */);
        UnresolvedCall();
        Mysekai.BGMSelectPresenter.LoadSettingFromSaveData(/* … */);
        goto B12;

    B10:
        if (x0 == 0) goto B14;

    B12:
        Mysekai.BGMSelectPresenter.Resume(/* … */);

    B13:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        // cmp x9, x8
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiBGMSelect.BootProcess);

    B9:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiBGMSelect.BootProcess);
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.BGMSelectPresenter.Dispose);

    B5:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.BGMSelectPresenter.OnFinishStartAnimation);

    B5:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if (x19 == 0) goto B8;
        Mysekai.BGMSelectPresenter.SetupBGMPlayerView(/* … */);
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B8;

    B5:
        if (x9 == 0) goto B7;
        // cmp x10, x8
        TailCall(Sekai.Mysekai.BGMSelectPresenter.PlayBgm);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnWillExit()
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

    private UniTask OnWillExitAsync()
    {
        // Async MoveNext: 544 bytes, 27 blocks, 10 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x1
        // Generated implementations: 2, 556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
