// Sekai.ScreenLayerVirtualLiveSetting
namespace Sekai;

class ScreenLayerVirtualLiveSetting
{
    public ScreenLayerVirtualLiveSetting()
    {
        TailCall(Sekai.ScreenLayer..ctor);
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
        // Async MoveNext: 896 bytes, 56 blocks, 24 conditional branches.
        // Async call: Sekai.AvatarSettingView.DestroyAvatarViewer x1
        // Generated implementations: 2, 908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.AvatarSettingView.SetupAvatar);

    B2:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.ShowBackground(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B21;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B19:
        if (x0 == 0) goto B23;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToAvatarHeader(/* … */);

    B21:
        if (x0 == 0) goto B23;
        TailCall(Sekai.AvatarSettingView.Initialize);

    B23:
        UnresolvedCall();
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
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
