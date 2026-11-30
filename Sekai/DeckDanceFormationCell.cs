// Sekai.DeckDanceFormationCell
namespace Sekai;

class DeckDanceFormationCell
{
    public DeckDanceFormationCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 == 0) goto B32;
        if (w8 == 0) goto B31;
        if (x20 == 0) goto B32;
        if (w8 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B31;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #2
        if (ArmCondition.LS) goto B31;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #4
        if (ArmCondition.LS) goto B31;
        // cmp w8, #4
        if (ArmCondition.LS) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    public void SetDancerCount(int dancerCount)
    {
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B109;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B109;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B109;
        // cmp w20, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B109;
        // cmp w20, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B109;
        // cmp w20, #4
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #4
        if (ArmCondition.HI) goto B19;
        TailJumpIndirect(x9);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        if (w9 == 0) goto B110;
        if (x9 == 0) goto B109;
        if (w8 == 0) goto B110;
        if (x0 == 0) goto B109;
        goto B108;

    B19:
        return;
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        if (x8 == 0) goto B109;
        if (w9 == 0) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        if (x9 == 0) goto B109;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        if (x0 == 0) goto B109;
        goto B108;
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #2
        if (ArmCondition.LS) goto B110;
        if (x8 == 0) goto B109;
        if (w9 == 0) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #2
        if (ArmCondition.LS) goto B110;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #2
        if (ArmCondition.LS) goto B110;
        if (x9 == 0) goto B109;
        // cmp w8, #2
        if (ArmCondition.LS) goto B110;
        if (x0 == 0) goto B109;
        goto B108;
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        if (x8 == 0) goto B109;
        if (w9 == 0) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        if (x8 == 0) goto B109;
        // cmp w9, #2
        if (ArmCondition.LS) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        if (x9 == 0) goto B109;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        if (x0 == 0) goto B109;
        goto B108;
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #4
        if (ArmCondition.LS) goto B110;
        if (x8 == 0) goto B109;
        if (w9 == 0) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #4
        if (ArmCondition.LS) goto B110;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #4
        if (ArmCondition.LS) goto B110;
        if (x8 == 0) goto B109;
        // cmp w9, #2
        if (ArmCondition.LS) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #4
        if (ArmCondition.LS) goto B110;
        if (x8 == 0) goto B109;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B110;
        if (x0 == 0) goto B109;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        // cmp w9, #4
        if (ArmCondition.LS) goto B110;
        if (x9 == 0) goto B109;
        // cmp w8, #4
        if (ArmCondition.LS) goto B110;
        if (x0 == 0) goto B109;

    B108:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
    }

    public void SetFormationPoint(int pointIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B10;
        goto B43;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B43;

    B10:
        CallIndirect(x9);
        // cmp w19, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:

    B17:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        // cmp w19, #2
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        goto B25;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        // cmp w19, #3
        if (ArmCondition.NE) goto B30;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B33;

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:

    B33:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        // cmp w19, #4
        if (ArmCondition.NE) goto B38;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B41;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:

    B41:
        if (x20 == 0) goto B43;
        TailJumpIndirect(x2);

    B43:
        UnresolvedCall();
    }

    public void SetJoin(bool isJoin)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
