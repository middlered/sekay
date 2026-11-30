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

    B5:
        UnityEngine.Object.DestroyImmediate(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B10;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B41;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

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
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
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
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B25;

    B5:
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

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B25;
        goto B23;

    B12:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B23;
        goto B25;

    B14:
        if (w9 == 0) goto B20;
        // cmn w9, #1
        if (ArmCondition.EQ) goto B20;
        // cmp w20, w8
        if (ArmCondition.EQ) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x0 != 0) goto B12;
        goto B25;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;

    B23:
        // cmp w20, w8
        if (ArmCondition.LT) goto B14;
        return;

    B25:
        UnresolvedCall();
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
