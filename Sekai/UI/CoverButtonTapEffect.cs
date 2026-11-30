// Sekai.UI.CoverButtonTapEffect
namespace Sekai.UI;

class CoverButtonTapEffect
{
    public CoverButtonTapEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        PaletteUtility.GetColor(/* … */);
        CallIndirect(x9);
        if (w8 == 0) goto B6;

    B6:
        return;
    }

    public override void OnButtonViewEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    public override void OnPressed()
    {
        UI.CoverButtonTapEffect.SetEffectGraphic(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOColor(/* … */);
        TailCall(Unresolved);
    }

    private void SetEffectGraphic()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        Extensions.ComponentExtensions.CopyTo<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B12;
        // cmp x9, x8
        if (x0 != 0) goto B13;
        goto B23;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B20;

    B12:
        if (x0 == 0) goto B23;

    B13:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x21 == 0) goto B23;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        Extensions.RectTransformExtensions.Stretch(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Transform.set_localScale(/* … */);
        goto B20;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B19:
        Extensions.ComponentExtensions.CopyFrom<object>(/* … */);

    B20:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x21 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        TailJumpIndirect(x2);

    B23:
        UnresolvedCall();
    }

}
