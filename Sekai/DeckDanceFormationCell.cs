// Sekai.DeckDanceFormationCell
namespace Sekai;

class DeckDanceFormationCell
{
    public DeckDanceFormationCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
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
        // cmp w20, #1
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
        // cmp w20, #2
        if (ArmCondition.LE) goto B117;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B131;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B149;
        // cmp w20, #5
        if (ArmCondition.NE) goto B179;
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
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B117:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B173;
        // cmp w20, #2
        if (ArmCondition.NE) goto B179;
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
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B131:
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
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B149:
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
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B173:
        if (x0 == 0) goto B109;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x8 == 0) goto B109;
        if (w9 == 0) goto B110;
        if (x9 == 0) goto B109;
        if (w8 == 0) goto B110;
        if (x0 == 0) goto B109;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B179:
        return;

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
    }

    public void SetFormationPoint(int pointIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        // cmp w19, #0
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        // cmp w19, #1
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        // cmp w19, #2
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        // cmp w19, #3
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B43;
        CallIndirect(x9);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x20 == 0) goto B43;
        // cmp w19, #4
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
