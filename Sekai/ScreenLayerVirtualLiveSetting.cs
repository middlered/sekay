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
        // Async MoveNext: 852 bytes, 53 blocks, 21 conditional branches.
        // Async call: Sekai.AvatarSettingView.DestroyAvatarViewer x1
        // Generated implementations: 2, 864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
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
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.ShowBackground(/* … */);

    B8:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B21;

    B26:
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
