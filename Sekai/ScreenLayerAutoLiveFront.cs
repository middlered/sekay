// Sekai.ScreenLayerAutoLiveFront
namespace Sekai;

class ScreenLayerAutoLiveFront
{
    public ScreenLayerAutoLiveFront()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnClickPause()
    {
        // Generated implementations: 2, 200 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B14;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x21 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B14:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B22;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B18:
        if (x20 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B21:
        return;

    B22:
        AutoLiveUtility.FinishConsecutiveAutoLive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B26;
        if (x21 == 0) goto B27;

    B24:
        AutoLiveUtility.ShowConsecutiveAutoLivePauseDialog(/* … */);
        if (x19 == 0) goto B30;

    B25:
        TailCall(Unresolved);

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        AutoLiveUtility.ShowConsecutiveAutoLivePauseDialog(/* … */);
        if (x19 != 0) goto B25;

    B30:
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
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected void OnHardwareBackKeyProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenLayerAutoLiveFront.OnClickPause);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        AutoLiveUtility.ResumeConsecutiveAutoLive(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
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
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Resume()
    {
        AutoLiveUtility.ResumeConsecutiveAutoLive(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailCall(Unresolved);
    }

    protected void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Application.platform;
        // cmp w0, #0xb
        if (ArmCondition.EQ) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.platform;
        // cmp w0, #0xb
        if (ArmCondition.NE) goto B8;

    B6:
        UnityEngine.Input.GetKeyDown(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerAutoLiveFront.OnHardwareBackKeyProcess);

    B8:
        return;
    }

    public Action get_OnResume()
    {
        return Result();
    }

    public void set_OnResume(Action value)
    {
        TailCall(Unresolved);
    }

}
