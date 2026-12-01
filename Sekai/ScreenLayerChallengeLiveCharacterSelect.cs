// Sekai.ScreenLayerChallengeLiveCharacterSelect
namespace Sekai;

class ScreenLayerChallengeLiveCharacterSelect
{
    public ScreenLayerChallengeLiveCharacterSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void CreateScreen(UIPartsLeftTabListCellBase.ViewData tab, Action<CharacterSelectCellBase> onClickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        ScreenLayerCharacterSelectBase.CreateScreen(/* … */);
        ChallengeLiveUtility.GetRemainingCount(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UserDataManager.GetUserOneTimeBehavior(/* … */);
        // cmp x0, #0
        // ccmp w20, #0, #4, eq
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        ChallengeLiveCharacterSelectCell.SetLockIcon(/* … */);
        goto B7;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        if ((w20 & (1UL << 0)) == 0) goto B34;
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        // cmp w11, w10
        if (ArmCondition.LO) goto B35;
        // cmp x9, x8
        if (ArmCondition.NE) goto B35;
        ChallengeLiveCharacterSelectCell.SetupTween(/* … */);
        goto B23;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B45;
        goto B41;
        goto B41;
        goto B41;
        goto B45;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B49;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsFirst()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetUserOneTimeBehavior(/* … */);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerCharacterSelectBase.OnBoot(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickCharacterCell(CharacterSelectCellBase clickCell)
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        // cmp w12, w10
        if (ArmCondition.HS) goto B10;
        // cmp w12, w10
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B41;
        goto B40;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B41;
        goto B40;

    B10:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B40;

    B41:
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        UserDataManager.GetUserOneTimeBehavior(/* … */);
        if (x0 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterChallengeLiveCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UserDataManager.GetUserCharacterLiveUsageCount(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x20 == 0) goto B40;
        if (x19 == 0) goto B40;
        if (x0 == 0) goto B40;
        TailCall(Sekai.ProgressReleaseConditionsDialog.Setup);

    B32:
        TailCall(Sekai.ScreenLayerChallengeLiveCharacterSelect.TransitionMusicSelect);

    B33:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B40;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        TailCall(Sekai.ChallengeLiveCharacterSelectDialog.Setup);

    B40:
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
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnExited);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerCharacterSelectBase.OnInitComponent(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.ChallengeLivePlayDayReward.Setup);

    B5:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        if (x19 == 0) goto B8;

    B3:
        // cmp w11, w9
        if (ArmCondition.HS) goto B9;
        // cmp w11, w9
        if (ArmCondition.LO) goto B10;

    B5:
        // cmp x9, x8
        goto B11;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B8:
        goto B11;

    B9:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B10:

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x4);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PlayDecide(CharacterSelectCellBase clickCell, bool isOrReleaseCondition = false)
    {
        TailCall(Sekai.ScreenLayerChallengeLiveCharacterSelect.TransitionMusicSelect);
    }

    private void TransitionMusicSelect(CharacterSelectCellBase clickCell, bool isOrReleaseCondition = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        CharacterSelectCellBase.EndAnimation(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B24;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        CharacterSelectCellBase.EndAnimationForSelect(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.EnableTapScreen(/* … */);
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B25;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B25;
        // cmp w19, #0
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
