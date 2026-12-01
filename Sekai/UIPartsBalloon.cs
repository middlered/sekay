// Sekai.UIPartsBalloon
namespace Sekai;

class UIPartsBalloon
{
    public UIPartsBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Fade(float endValue, float duration)
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void FitText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B8;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B25;

    B8:
        if (x20 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.RectOffset>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B11:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;

    B12:
        // cmp x9, x8
        if (x0 != 0) goto B18;
        goto B27;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B15:
        if (x21 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B12;

    B17:
        if (x0 == 0) goto B27;

    B18:
        CallIndirect(x9);
        if (x20 == 0) goto B27;
        _ = UnityEngine.RectOffset.left;
        _ = UnityEngine.RectOffset.right;
        // fcmp s1, s0
        if (x8 == 0) goto B27;
        _ = UnityEngine.RectOffset.top;
        _ = UnityEngine.RectOffset.bottom;
        if (x21 == 0) goto B27;
        // fcmp s0, s1
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B27;
        _ = TMPro.TMP_Text.transform;
        if (x0 == 0) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B25:
        if (x20 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public void SetTextPosition(Vector2 pos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = TMPro.TMP_Text.transform;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B8:
        UnresolvedCall();
    }

    public string get_Message()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public string get_MessageText()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void set_Enable(bool value)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void set_Message(string value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x20 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void set_MessageText(string value)
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        TailCall(Sekai.UIPartsBalloon.FitText);

    B2:
        UnresolvedCall();
    }

}
