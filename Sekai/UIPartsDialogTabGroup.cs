// Sekai.UIPartsDialogTabGroup
namespace Sekai;

class UIPartsDialogTabGroup
{
    public UIPartsDialogTabGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnTabSelectedChanged()
    {
        TailCall(Sekai.UIPartsDialogTabGroup.SetupTab);
    }

    public void Setup()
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
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B16;
        goto B18;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B18;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        TailCall(Sekai.UIPartsDialogTabGroup.SetupTab);

    B18:
        UnresolvedCall();
    }

    public void Setup(int tabCount)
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

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.MI) goto B10;
        goto B6;

    B43:
        UnityEngine.Object.DestroyImmediate(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B10;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B43;
        UnresolvedCall();
        goto B43;

    B10:
        // cmp w21, #1
        if (ArmCondition.LT) goto B35;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B36;

    B13:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B41;
        if (x0 == 0) goto B41;
        UnityEngine.Behaviour.set_enabled(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x23 == 0) goto B41;
        CallIndirect(x9);
        UnresolvedCall();
        if (ArmCondition.NE) goto B13;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        goto B35;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B23:
        if (x21 == 0) goto B41;
        if (x0 == 0) goto B41;
        UnityEngine.Behaviour.set_enabled(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B41;
        CallIndirect(x9);
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B51;
        if (w9 == 0) goto B52;

    B49:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B54;

    B51:
        UnresolvedCall();
        if (w9 != 0) goto B49;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B54;

    B27:
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);

    B54:
        if (x8 == 0) goto B41;
        if (x21 == 0) goto B41;
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B34;
        System.Array.Clear(/* … */);
        goto B34;

    B33:

    B34:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B35:
        return;

    B36:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B41;
        if (x0 == 0) goto B41;
        UnityEngine.Behaviour.set_enabled(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x19 != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        CallIndirect(x9);
        UnresolvedCall();
    }

    private void SetupTab()
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B50;
        goto B25;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B25;

    B50:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (w8 == 0) goto B54;
        if (x21 == 0) goto B55;

    B52:
        if (x20 != 0) goto B58;
        goto B25;

    B54:
        UnresolvedCall();
        if (x21 != 0) goto B52;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B25;

    B58:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindLastIndex(/* … */);
        if (x0 == 0) goto B25;
        goto B60;

    B29:

    B30:
        UnityEngine.GameObject.SetActive(/* … */);

    B31:
        if (x0 == 0) goto B25;

    B60:
        // cmp w21, w8
        if (ArmCondition.GE) goto B48;
        // cmp w20, w21
        if (ArmCondition.EQ) goto B65;
        if (w8 == 0) goto B65;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B46;

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;
        goto B21;

    B65:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B67;
        if (w9 == 0) goto B43;

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;
        goto B18;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B21:
        if (x0 == 0) goto B25;
        goto B30;

    B67:
        UnresolvedCall();
        if (w9 != 0) goto B40;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B18:
        if (x0 != 0) goto B29;

    B25:
        UnresolvedCall();

    B48:
        return;
    }

    public void ShowBadge(int index, bool isShow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public CustomIndexToggleGroup get_ToggleGroup()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
