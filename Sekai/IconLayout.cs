// Sekai.IconLayout
namespace Sekai;

class IconLayout
{
    public IconLayout()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetIcon(IconLayout.IconData[] iconDataList)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B6:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        IconLayout.SetupIcon(/* … */);
        if (x23 == 0) goto B28;
        UIPartsIcon.SetSize(/* … */);
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B6;

    B10:
        IconLayout.SetLayout(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        // fcmp s0, s1
        UIPartsIcon.SetLayoutContent(/* … */);
        goto B11;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        // cmp w8, #0
        if (ArmCondition.LE) goto B27;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        IconLayout.SetupIcon(/* … */);
        if (x21 == 0) goto B28;
        UIPartsIcon.SetSize(/* … */);
        UnresolvedCall();

    B27:
        IconLayout.SetLayout(/* … */);

    B28:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetLayout()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        TailCall(UnityEngine.Canvas.ForceUpdateCanvases);

    B5:
        UnresolvedCall();
    }

    private void SetupIcon(UIPartsIcon icon, IconLayout.IconData iconData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #0
        if ((w9 & (1UL << 0)) == 0) goto B10;
        if ((w21 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B14;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B16;
        UIPartsIcon.Setup(/* … */);
        return;

    B10:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B16;
        UIPartsIcon.Setup(/* … */);
        return;

    B12:
        if (x19 == 0) goto B16;
        UIPartsIcon.Setup(/* … */);
        return;

    B14:
        if (x19 == 0) goto B16;
        UIPartsIcon.Setup(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

}
