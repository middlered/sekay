// Sekai.UI.UIPartsReleaseConditionsBalloon
namespace Sekai.UI;

class UIPartsReleaseConditionsBalloon
{
    public UIPartsReleaseConditionsBalloon()
    {
        TailCall(Sekai.UI.UIPartsCommonBalloon..ctor);
    }

    protected override void AdjustSize(RectOffset padding)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B17;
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
        if (x0 == 0) goto B17;
        // cmp w25, #0
        goto B21;

    B20:
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        Extensions.RectTransformExtensions.SetAnchor(/* … */);
        _ = UI.UIPartsCommonBalloon.MainTextRt;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 == 0) goto B17;

    B21:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UI.UIPartsCommonBalloon.AdjustSize);

    B17:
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

    public void Setup(UIPartsReleaseConditionsBalloon.ViewData viewData)
    {
        UnresolvedCall();
        UI.UIPartsReleaseConditionsBalloon.SetupTransitionButton(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B9:
        UnresolvedCall();
    }

    private void SetupTransitionButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp x8, #0
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
