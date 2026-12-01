// Sekai.ScreenLayerBondsCharacterSelect
namespace Sekai;

class ScreenLayerBondsCharacterSelect
{
    public ScreenLayerBondsCharacterSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void AnimationCurrentUnitCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        CharacterSelectCellBase.StartAnimation(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeState(ScreenLayerBondsCharacterSelect.ScreenState screenState)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B5;
        ScreenLayerBondsCharacterSelect.UpdateCurrentUnitCell(/* … */);
        ScreenLayerBondsCharacterSelect.AnimationCurrentUnitCell(/* … */);
        ScreenLayerBondsCharacterSelect.UpdateMessageText(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;

    B3:
        if (w8 != 0) goto B5;
        TailCall(Sekai.ScreenLayerBondsCharacterSelect.ResetOnUIBackScreen);

    B5:
        return;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B9:
        TailCall(Sekai.ScreenLayerBondsCharacterSelect.OverrideOnUIBackScreen);
    }

    protected override void CreateScreen(UIPartsLeftTabListCellBase.ViewData tab, Action<CharacterSelectCellBase> onClickCell)
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.CreateScreen);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetBootData<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        goto B13;

    B8:
        if (x19 == 0) goto B10;

    B13:
        // cmp w8, #0
        ScreenLayerCharacterSelectBase.OnBoot(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnClickCharacterCell(CharacterSelectCellBase clickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B25;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x20 == 0) goto B50;
        // cmp w11, w10
        if (ArmCondition.LO) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        _ = BondsCharacterSelectCell.IsSelected;
        if (w0 == 0) goto B26;
        goto B24;

    B21:
        if (x20 == 0) goto B50;
        if (x8 == 0) goto B50;

    B24:
        ScreenLayerBondsCharacterSelect.ChangeState(/* … */);

    B25:
        return;

    B26:
        if (x8 == 0) goto B50;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x20 == 0) goto B50;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B50;
        ScreenManager.PushUIScreen(/* … */);
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B34;

    B33:
        CharacterSelectCellBase.EndAnimationForSelect(/* … */);

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B49;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;
        goto B44;

    B43:
        // cmp x10, x9

    B44:
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (x20 == 0) goto B51;
        _ = BondsCharacterSelectCell.IsSelected;
        if ((w0 & (1UL << 0)) != 0) goto B33;
        CharacterSelectCellBase.EndAnimation(/* … */);
        goto B34;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        goto B69;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        ScreenLayerCharacterSelectBase.OnInitComponent(/* … */);
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B3:
        ScreenManager.ShowBackground(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        ScreenLayerBondsCharacterSelect.OverrideOnUIBackScreen(/* … */);

    B5:
        TailCall(Sekai.ScreenLayerBondsCharacterSelect.UpdateMessageText);

    B10:
        UnresolvedCall();
        ScreenLayerCharacterSelectBase.OnInitComponent(/* … */);
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x20 == 0) goto B11;

    B6:
        // cmp w11, w9
        if (ArmCondition.HS) goto B12;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;

    B8:
        // cmp x9, x8
        goto B14;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B11:
        goto B14;

    B12:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B8;

    B13:

    B14:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayerBondsCharacterSelect.UpdateCurrentUnitCell);
    }

    private IEnumerator OnWaitAnimtionCoroutine()
    {
        // Generated implementations: 6, 908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B8:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    private void OverrideOnUIBackScreen()
    {
        // Generated implementations: 1, 508 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B9;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B9:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Reset()
    {
        return;
    }

    private void ResetOnUIBackScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void SetActiveCharacterIcon(bool isActive)
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIPartsCharacterIcon.set_CharacterId);

    B4:
        UnresolvedCall();
    }

    private void UpdateCurrentUnitCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.HS) goto B16;

    B12:
        if (w8 == 0) goto B17;

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x20 == 0) goto B28;
        BondsCharacterSelectCell.ShowPartnerCharacterCell(/* … */);
        goto B19;

    B16:
        // cmp x9, x8
        if (w8 != 0) goto B13;

    B17:
        if (x20 == 0) goto B29;
        BondsCharacterSelectCell.ShowMainCharacterCell(/* … */);

    B19:
        if (x25 == 0) goto B27;
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B26;
        // cmp w8, w9
        BondsCharacterSelectCell.set_IsSelected(/* … */);
        goto B4;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B30;

    B26:
        UnresolvedCall();
        goto B30;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateMessageText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B18;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B32;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B19;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;
        goto B39;

    B18:
        return;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B30:
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);

    B32:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UIPartsCharacterIcon.set_CharacterId);

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B39;

    B37:
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);

    B39:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        TailCall(Sekai.UIPartsCharacterIcon.set_CharacterId);

    B19:
        UnresolvedCall();
    }

}
