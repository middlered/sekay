// Sekai.ScreenLayerLoginBonusBase
namespace Sekai;

class ScreenLayerLoginBonusBase
{
    protected ScreenLayerLoginBonusBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected void ChangeState(ScreenLayerLoginBonusBase.State state)
    {
        return;
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        return;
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
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.LoginBonusFrontCover.Setup);

    B2:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected virtual void RegisterThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B7:
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B7;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    protected void SetNextWithReceiveAnimation(bool isDelayCall)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        CP.DelayCall.Reserve(/* … */);
        TailCall(Unresolved);

    B4:
        if (x0 == 0) goto B6;
        CallIndirect(x9);

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.GE) goto B11;
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B12;
        TailCall(Sekai.LoginBonusCell.SetNext);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    private void ShowReward(int resourceBoxId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B6;
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B6:
        UnresolvedCall();
    }

    protected void ShowRewardScreen(LoginBonusCell cell, bool isDelayCall = false)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (w21 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        CP.DelayCall.Reserve(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B6:
        TailJumpIndirect(x2);

    B7:
        if (x0 == 0) goto B9;
        CallIndirect(x9);

    B9:
        UnresolvedCall();
        ScreenLayerLoginBonusBase.ShowReward(/* … */);
        if (x0 == 0) goto B12;
        LoginBonusCell.SkipReceiveAnimation(/* … */);
        if (x8 != 0) goto B6;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public Action get_OnFinishLoginBonusEvent()
    {
        return Result();
    }

    public Action get_OnStartLoginBonusEvent()
    {
        return Result();
    }

    protected ScreenLayerLoginBonusBase.State get_currentState()
    {
        return Result();
    }

    public void set_OnFinishLoginBonusEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStartLoginBonusEvent(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_currentState(ScreenLayerLoginBonusBase.State value)
    {
        return;
    }

}
