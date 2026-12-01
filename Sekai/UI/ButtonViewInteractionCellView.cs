// Sekai.UI.ButtonViewInteractionCellView
namespace Sekai.UI;

class ButtonViewInteractionCellView
{
    static ButtonViewInteractionCellView()
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Lazy<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public ButtonViewInteractionCellView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void OnPressed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B29:
        if (w9 == 0) goto B32;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B27;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B8:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B28;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B28;
        _ = System.Lazy<__Il2CppFullySharedGenericType>.Value;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B30;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B19:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public override void OnReleased()
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B20:
        if (x0 == 0) goto B21;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B21:
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B22:
        if (x0 == 0) goto B23;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B23:
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B24:
        return;
    }

}
