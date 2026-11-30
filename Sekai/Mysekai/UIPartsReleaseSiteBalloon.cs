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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B7;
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
        // cmp w25, #0
        goto B11;

    B7:
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        Extensions.RectTransformExtensions.SetAnchor(/* … */);
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B12;

    B11:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UI.UIPartsCommonBalloon.AdjustSize);

    B12:
        UnresolvedCall();
    }

    private void OnTransition()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(UIPartsReleaseSiteViewData viewData)
    {
        UnresolvedCall();
        if (w8 == 0) goto B2;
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
        if (w8 == 0) goto B5;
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
