// Sekai.ScreenLayerMysekaiAvatarCostumeSetting
namespace Sekai;

class ScreenLayerMysekaiAvatarCostumeSetting
{
    public ScreenLayerMysekaiAvatarCostumeSetting()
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
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeUserAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B12;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B6;

    B12:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B13:
        TailJumpIndirect(x2);

    B10:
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
        if (x0 == 0) goto B2;
        AvatarSettingView.DestroyAvatarViewer(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.AvatarSettingView.SetupAvatar);

    B5:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.ScreenLayerMysekaiAvatarCostumeSetting.SetupAvatarSettingView);
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B10:
        if (x20 == 0) goto B13;
        ScreenLayerMysekaiMultiplayUI.SetupAvatarMotionSelector(/* … */);
        ScreenLayerMysekaiMultiplayUI.Show(/* … */);

    B12:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B13:
        UnresolvedCall();
    }

    private void SetupAvatarSettingView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        AvatarSettingView.Initialize(/* … */);
        UnityEngine.LayerMask.NameToLayer(/* … */);
        UnityEngine.LayerMask.op_Implicit(/* … */);
        if (x0 == 0) goto B6;
        AvatarSettingView.SetCameraCullingMask(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.AvatarSettingView.SetAvatarModelLayer);

    B6:
        UnresolvedCall();
    }

}
