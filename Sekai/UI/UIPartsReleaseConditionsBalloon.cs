// Sekai.UI.UIPartsReleaseConditionsBalloon
namespace Sekai.UI;

class UIPartsReleaseConditionsBalloon
{
    public UIPartsReleaseConditionsBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void AdjustSize(RectOffset padding)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s2, s0
        if (x20 == 0) goto B17;
        _ = UnityEngine.RectOffset.left;
        _ = UnityEngine.RectOffset.right;
        _ = UnityEngine.RectOffset.top;
        _ = UnityEngine.RectOffset.bottom;
        UnresolvedCall();
        CallConstructor<UnityEngine.RectOffset>(/* … */);
        if (x0 == 0) goto B17;
        _ = TMPro.TMP_Text.rectTransform;
        Extensions.RectTransformExtensions.SetAnchor(/* … */);
        if (x0 == 0) goto B17;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B17;
        goto B44;

    B41:
        if (x0 == 0) goto B17;
        _ = TMPro.TMP_Text.rectTransform;
        Extensions.RectTransformExtensions.SetAnchor(/* … */);
        if (x0 == 0) goto B17;
        _ = TMPro.TMP_Text.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B17;

    B44:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UI.UIPartsCommonBalloon.AdjustSize);

    B17:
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

    public void Setup(UIPartsReleaseConditionsBalloon.ViewData viewData)
    {
        UnresolvedCall();
        UI.UIPartsReleaseConditionsBalloon.SetupTransitionButton(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        CallIndirect(x9);

    B22:
        UI.UIPartsCommonBalloon.SetCanvas(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B25;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B25:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);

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
