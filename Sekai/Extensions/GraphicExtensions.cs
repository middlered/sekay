// Sekai.Extensions.GraphicExtensions
namespace Sekai.Extensions;

class GraphicExtensions
{
    public static void SetOpacity(Graphic graphic, float alpha)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public static void ShowDisable<T>(T self, bool isOn, bool rebuildIfExists = false)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B49;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B11;

    B7:
        if (x24 != 0) goto B22;
        goto B12;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (x24 != 0) goto B22;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B46;

    B14:
        if ((w9 & (1UL << 0)) == 0) goto B47;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B31;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B26:
        if (w22 == 0) goto B31;
        if (x23 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnityEngine.Object.Destroy(/* … */);

    B31:
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B33:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        Extensions.ComponentExtensions.CopyTo<object>(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x23 == 0) goto B49;
        CallIndirect(x9);
        _ = UnityEngine.UI.Graphic.rectTransform;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        _ = UnityEngine.GameObject.transform;
        if (x21 == 0) goto B49;
        UnityEngine.Transform.SetParent(/* … */);
        Extensions.RectTransformExtensions.Stretch(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Transform.set_localScale(/* … */);
        goto B43;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B33;

    B42:
        if (x23 == 0) goto B49;

    B43:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B49;
        TailCall(UnityEngine.GameObject.SetActive);

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B46:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B49:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
