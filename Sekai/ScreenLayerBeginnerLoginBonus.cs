// Sekai.ScreenLayerBeginnerLoginBonus
namespace Sekai;

class ScreenLayerBeginnerLoginBonus
{
    public ScreenLayerBeginnerLoginBonus()
    {
        TailCall(Sekai.ScreenLayerLoginBonusBase..ctor);
    }

    protected override void EndScreen()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.LoginBonusFrontCover.Hide);

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UI.UITextureLoader.LoadSync(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
        UnresolvedCall();
    }

    public void OnClickScreen()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        ScreenLayerLoginBonusBase.SetNextWithReceiveAnimation(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        TailCall(Sekai.ScreenLayerLoginBonusBase.ShowRewardScreen);

    B4:
        // cmp w8, #2
        if (ArmCondition.HS) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;

    B7:
        UnresolvedCall();

    B8:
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
        TailCall(Sekai.ScreenLayerLoginBonusBase.OnExited);
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLoginBonusBase.OnFinishStartAnimation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LoginBonusFrontCover.Show);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.ScreenLayerLoginBonusBase.OnInitComponent);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void Setup(UserLoginBonus userLoginBonus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        goto B22;

    B4:

    B22:
        CallIndirect(x9);
        if (x24 == 0) goto B20;
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B11;

    B9:

    B23:
        // cmp x25, x8
        if (ArmCondition.GE) goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetBeginnerLoginBonusFromDay(/* … */);
        if (x0 == 0) goto B23;
        if (x22 == 0) goto B20;
        LoginBonusCell.Setup(/* … */);
        LoginBonusCell.SetNum(/* … */);
        LoginBonusCell.SetFrameVisible(/* … */);
        // cmp w21, w23
        if (ArmCondition.GE) goto B25;
        LoginBonusCell.SetReceive(/* … */);

    B25:
        // cmp w21, w23
        if (ArmCondition.NE) goto B9;
        goto B9;

    B18:
        // cmp w8, #1
        if (ArmCondition.GE) goto B21;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
    }

}
