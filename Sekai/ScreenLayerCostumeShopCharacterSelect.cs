// Sekai.ScreenLayerCostumeShopCharacterSelect
namespace Sekai;

class ScreenLayerCostumeShopCharacterSelect
{
    public ScreenLayerCostumeShopCharacterSelect()
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase..ctor);
    }

    protected override void CreateScreen(UIPartsLeftTabListCellBase.ViewData tab, Action<CharacterSelectCellBase> onClickCell)
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.CreateScreen);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayerCharacterSelectBase.OnBoot(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        CharacterSelectCellBase.EndAnimation(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B29;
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
        if (x19 == 0) goto B30;
        if (x8 == 0) goto B30;
        UnresolvedCall();
        if (x20 == 0) goto B30;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        goto B28;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B26:
        if (x20 == 0) goto B30;
        ScreenLayerCostumeShop.Setup(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnExitStart);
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
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    protected override void OnScreenStart()
    {
        TailCall(Sekai.ScreenLayerCharacterSelectBase.OnScreenStart);
    }

    protected override void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerCharacterSelectBase.OnSelectedTab(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x4);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void UpdateCharacterReadHistory()
    {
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B49;
        ReadHistoryData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        CallIndirect(x9);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B53;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B55;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B17;
        // cmp w25, w9
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B37;
        if (x0 == 0) goto B38;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B30:

    B31:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B52;
        // cmp w25, #7
        if (ArmCondition.EQ) goto B5;
        if (w25 == 0) goto B5;
        goto B47;

    B35:
        UnresolvedCall();
        goto B57;

    B36:
        UnresolvedCall();
        goto B57;

    B37:
        UnresolvedCall();
        goto B57;

    B38:
        UnresolvedCall();
        goto B57;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B47:

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B59;

    B49:
        return;

    B50:

    B51:
        UnresolvedCall();
        goto B71;

    B52:
        UnresolvedCall();
        goto B57;

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        UnresolvedCall();
        goto B57;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();

    B59:
        UnresolvedCall();
        goto B51;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B67;
        goto B70;

    B67:
        goto B70;
        goto B70;
        goto B70;

    B70:

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        goto B48;

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator UpdateReadHistory()
    {
        // Generated implementations: 6, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator UpdateTabReadHistory()
    {
        // Generated implementations: 12, 5680 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
