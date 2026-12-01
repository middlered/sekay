// Sekai.FavoriteCharacterSelectGachaDialog
namespace Sekai;

class FavoriteCharacterSelectGachaDialog
{
    public FavoriteCharacterSelectGachaDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void AdjustLayoutToCenter()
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

    B2:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B67;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;

    B6:
        if (x19 == 0) goto B68;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B67;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B68;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B67;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;

    B17:
        if (x19 == 0) goto B68;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B32;
        goto B23;

    B20:
        if (x23 == 0) goto B68;
        CallIndirect(x9);

    B22:
        _ = UnityEngine.Transform.childCount;
        // cmp w21, w0
        if (ArmCondition.GE) goto B32;

    B23:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B22;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        goto B30;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B30:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        goto B20;

    B32:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B68;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (x21 == 0) goto B41;
        if (ArmCondition.LT) goto B48;
        goto B37;

    B36:
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.GE) goto B47;

    B37:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B36;
        UnresolvedCall();
        goto B36;

    B41:
        if (ArmCondition.LT) goto B68;

    B43:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B68;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B68;
        _ = UnityEngine.Transform.childCount;
        // cmp w22, w0
        if (ArmCondition.LT) goto B43;

    B47:
        if (x21 == 0) goto B68;

    B48:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B69;
        UnityEngine.Transform.SetParent(/* … */);
        goto B49;

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B58:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B62;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        goto B65;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B65;

    B63:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B68;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B65:
        if (x20 == 0) goto B68;
        UnityEngine.UI.LayoutGroup.set_childAlignment(/* … */);
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_childControlWidth(/* … */);
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_childControlHeight(/* … */);
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_childForceExpandWidth(/* … */);
        UnityEngine.UI.HorizontalOrVerticalLayoutGroup.set_childForceExpandHeight(/* … */);

    B67:
        return;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ClearOtherUnitSelections(int selectedIndex)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp x20, x9
        if (ArmCondition.GE) goto B7;
        // cmp x21, x20
        if (ArmCondition.EQ) goto B2;
        if (x0 == 0) goto B8;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.ClearSelection(/* … */);
        goto B2;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(List<UnitType> unitTypes, Dictionary<int, HashSet<int>> characterIdsArray, Action<int> onDecide)
    {
        // Generated implementations: 1, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x24 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B27;
        goto B7;

    B6:
        if (x8 == 0) goto B21;

    B7:
        // cmp w24, w9
        if (ArmCondition.GE) goto B22;
        if (x8 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (x8 == 0) goto B21;
        // cmp w24, w9
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B21;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.SetDotLineVisible(/* … */);
        if (x20 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        FavoriteCharacterSelectGachaDialog.SetupUnitCharacterIcons(/* … */);
        goto B6;

    B16:
        if (x8 == 0) goto B21;
        // cmp w24, w9
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B7;

    B21:
        UnresolvedCall();

    B22:
        if ((w28 & (1UL << 31)) != 0) goto B28;
        // cmp w28, w9
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B21;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.SetDotLineVisible(/* … */);
        // cmp w25, #4
        if (ArmCondition.GT) goto B28;
        FavoriteCharacterSelectGachaDialog.AdjustLayoutToCenter(/* … */);
        goto B28;

    B27:
        // cmp w9, #1
        if (ArmCondition.GE) goto B30;

    B28:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        FavoriteCharacterSelectGachaDialog.UpdateDecideButtonState(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void SetupUnitCharacterIcons(int index, HashSet<int> characterIdsArray)
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w9, w22
        if (ArmCondition.LS) goto B11;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B10;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.Setup(/* … */);
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void UpdateDecideButtonState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B12;
        // cmn w20, #1
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        // cmn w20, #1
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B12:
        UnresolvedCall();
    }

}
