// Sekai.ScreenLayerNormalLoginBonus
namespace Sekai;

class ScreenLayerNormalLoginBonus
{
    public ScreenLayerNormalLoginBonus()
    {
        TailCall(Sekai.ScreenLayerLoginBonusBase..ctor);
    }

    protected override void EndScreen()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.LoginBonusFrontCover.Hide);

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B18;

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
        if (x0 == 0) goto B18;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.AddScreen(/* … */);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerLive2DCharacter.SetupCharacter(/* … */);
        if (x0 == 0) goto B18;
        ScreenLayerLive2DCharacter.GetUnitType(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B18;
        UI.UITextureLoader.LoadSync(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void OnClickScreen()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        ScreenLayerLoginBonusBase.SetNextWithReceiveAnimation(/* … */);
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        ScreenLayerLoginBonusBase.ShowRewardScreen(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerLive2DCharacter.SetOnFinishSerif);

    B5:
        // cmp w8, #2
        if (ArmCondition.HS) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void OnClickSkip()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        ScreenLayerLoginBonusBase.SetNextWithReceiveAnimation(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B13;
        ScreenLayerLoginBonusBase.ShowRewardScreen(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenLayerLive2DCharacter.SetOnFinishSerif);

    B7:
        // cmp w8, #2
        if (ArmCondition.HS) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B9:
        return;

    B10:
        ScreenLayerLoginBonusBase.ChangeState(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.LoginBonusFrontCover.Hide);

    B12:
        UnresolvedCall();

    B13:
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

    private void OnFinishLoadLive2dMdel()
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.LoginBonusFrontCover.Show);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (x0 == 0) goto B6;
        ScreenLayerLive2DCharacter.SetEnableTap(/* … */);
        if (x0 == 0) goto B6;
        ScreenLayerLive2DCharacter.SetVisibleTalkWindowAll(/* … */);
        TailCall(Sekai.ScreenLayerLoginBonusBase.OnInitComponent);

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

    public void Setup(UserLoginBonus userLoginBonus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        goto B5;

    B4:

    B5:
        CallIndirect(x9);
        if (x24 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B9;

    B8:
        // cmp w25, w8
        if (ArmCondition.GE) goto B17;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetLoginBonusFromDay(/* … */);
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        LoginBonusCell.Setup(/* … */);
        LoginBonusCell.SetNum(/* … */);
        // cmp w21, w23
        if (ArmCondition.LT) goto B20;
        // cmp w28, w25
        if (ArmCondition.NE) goto B8;
        goto B16;

    B20:
        LoginBonusCell.SetReceive(/* … */);
        // cmp w28, w25
        if (ArmCondition.NE) goto B8;

    B16:
        goto B8;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void Uninit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        ScreenLayerLive2DCharacter.SetOnFinishSerif(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.RemoveScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B10:
        UnresolvedCall();
    }

}
