// Sekai.ScreenLayerCharacterSelectBase
namespace Sekai;

class ScreenLayerCharacterSelectBase
{
    protected ScreenLayerCharacterSelectBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeMessageText(string text)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected virtual void CreateScreen(UIPartsLeftTabListCellBase.ViewData tab, Action<CharacterSelectCellBase> onClickCell)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B79;
        // cmp w11, w10
        if (ArmCondition.LO) goto B79;
        // cmp x9, x8
        if (ArmCondition.NE) goto B79;
        CharacterUtility.GetUnitCharacters(/* … */);
        if (x0 == 0) goto B79;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        UnityEngine.Transform.SetParent(/* … */);
        goto B8;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x23 == 0) goto B79;
        // cmp w8, #5
        if (x0 == 0) goto B79;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B22;

    B21:

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B68;
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x0 == 0) goto B72;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B73;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B76;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        goto B21;

    B37:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B71;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B70;
        UnresolvedCall();
        goto B21;

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if (x0 == 0) goto B79;
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        CallIndirect(x9);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B51;
        if (x20 == 0) goto B52;

    B49:
        // cmp x9, x8
        UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(/* … */);
        if (x0 != 0) goto B53;
        goto B79;

    B51:
        UnresolvedCall();
        if (x20 != 0) goto B49;

    B52:
        UnityEngine.UI.LayoutRebuilder.MarkLayoutForRebuild(/* … */);
        if (x0 == 0) goto B79;

    B53:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B65;
        CharacterSelectCellBase.StartAnimation(/* … */);
        goto B55;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B78;

    B66:
        UnresolvedCall();
        goto B78;

    B67:
        UnresolvedCall();
        goto B78;

    B68:
        UnresolvedCall();
        goto B78;

    B69:
        UnresolvedCall();
        goto B78;

    B70:
        UnresolvedCall();
        goto B78;

    B71:
        UnresolvedCall();
        goto B78;

    B72:
        UnresolvedCall();
        goto B78;

    B73:
        UnresolvedCall();
        goto B78;

    B74:
        UnresolvedCall();
        goto B78;

    B75:
        UnresolvedCall();
        goto B78;

    B76:
        UnresolvedCall();
        goto B78;

    B77:
        UnresolvedCall();

    B78:

    B79:
        UnresolvedCall();
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B118;
        goto B110;
        goto B114;
        goto B118;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();

    B113:
        UnresolvedCall();
        goto B122;

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B18;
        UnresolvedCall();

    B117:
        UnresolvedCall();
        goto B122;

    B118:
        // cmp w1, #1
        if (ArmCondition.NE) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B64;
        UnresolvedCall();

    B121:
        UnresolvedCall();

    B122:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void CreateTab()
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
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B30;
        CallIndirect(x9);
        goto B29;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        CallConstructor<UI.UIPartsLeftTabListUnitLogoCell.LogoViewData>(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B30;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B29:
        CallIndirect(x9);
        return;

    B30:
        UnresolvedCall();
    }

    protected bool EnabledCharacterForBeta1(int characterId)
    {
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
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
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.Destroy(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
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
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        AssetManager.Dispose(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerCharacterSelectBase.CreateTab(/* … */);
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerCharacterSelectBase.CreateTab(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B6:
        if (x8 == 0) goto B19;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    protected virtual void OnSelectedTab(UIPartsLeftTabListCellBase.ViewData tab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w9
        if (ArmCondition.HS) goto B7;
        // cmp w11, w9
        if (ArmCondition.LO) goto B8;

    B5:
        // cmp x9, x8
        TailCall(Unresolved);

    B6:
        TailCall(Unresolved);

    B7:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B8:
        TailCall(Unresolved);
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    protected void SetCurrentTab(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

}
