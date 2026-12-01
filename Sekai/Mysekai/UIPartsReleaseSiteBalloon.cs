// Sekai.Mysekai.UIPartsReleaseSiteBalloon
namespace Sekai.Mysekai;

class UIPartsReleaseSiteBalloon
{
    public UIPartsReleaseSiteBalloon()
    {
        TailCall(Sekai.UI.UIPartsCommonBalloon..ctor);
    }

    protected override void AdjustSize(RectOffset padding)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B12;
        // fcmp s2, s0
        _ = UnityEngine.RectOffset.left;
        _ = UnityEngine.RectOffset.right;
        _ = UnityEngine.RectOffset.top;
        _ = UnityEngine.RectOffset.bottom;
        UnresolvedCall();
        CallConstructor<UnityEngine.RectOffset>(/* … */);
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        Extensions.RectTransformExtensions.SetAnchor(/* … */);
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        if (x0 == 0) goto B12;
        goto B18;

    B15:
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        Extensions.RectTransformExtensions.SetAnchor(/* … */);
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B12;

    B18:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UI.UIPartsCommonBalloon.AdjustSize);

    B12:
        UnresolvedCall();
    }

    private void OnTransition()
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(UIPartsReleaseSiteViewData viewData)
    {
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Mysekai.UIPartsReleaseSiteBalloon.SetupTransitionButton(/* … */);

    B2:
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);
    }

    private void SetupTransitionButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void Show(string description)
    {
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);
    }

}
