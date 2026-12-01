// Sekai.UIPartsDialogButtonGroup
namespace Sekai;

class UIPartsDialogButtonGroup
{
    public UIPartsDialogButtonGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetButtonSize(UIPartsCommonButton.SizeEnum size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        if (x0 == 0) goto B9;
        UI.UIPartsCommonButton.SetSize(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(int buttonCount)
    {
        // Generated implementations: 3, 96 bytes total.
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

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.MI) goto B10;
        goto B6;

    B48:
        UnityEngine.Object.DestroyImmediate(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B10;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B48;
        UnresolvedCall();
        goto B48;

    B10:
        // cmp w19, #1
        if (ArmCondition.LT) goto B43;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        goto B14;

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (ArmCondition.EQ) goto B16;

    B14:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B16:
        // cmp w19, #3
        if (ArmCondition.NE) goto B20;
        if (w8 == 0) goto B28;
        if (x21 != 0) goto B32;
        goto B29;

    B20:
        // cmp w19, #4
        if (ArmCondition.LT) goto B33;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x19 != 0) goto B27;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        goto B41;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B33:
        if (w8 == 0) goto B36;
        if (x21 != 0) goto B51;
        goto B37;

    B36:
        UnresolvedCall();
        if (x21 != 0) goto B51;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B43;

    B41:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B44;
        UI.UIPartsCommonButton.SetPrimary(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();

    B45:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
    }

}
