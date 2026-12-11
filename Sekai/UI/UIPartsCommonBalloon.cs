// Sekai.UI.UIPartsCommonBalloon
namespace Sekai.UI;

class UIPartsCommonBalloon
{
    public UIPartsCommonBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustSize()
    {
        TailJumpIndirect(x3);
    }

    protected virtual void AdjustSize(RectOffset padding)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        TMPro.TMP_Text.set_enableWordWrapping(/* … */);

    B2:
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x19 == 0) goto B24;
        _ = UnityEngine.RectOffset.horizontal;
        _ = UnityEngine.RectOffset.vertical;
        if (x0 == 0) goto B24;
        _ = UI.CustomTextMesh.RectTransform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s2, s8
        if (ArmCondition.LE) goto B9;
        if (x0 == 0) goto B24;
        CallIndirect(x9);

    B9:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B12;
        if (x0 == 0) goto B24;
        CallIndirect(x9);

    B12:
        if (x0 == 0) goto B24;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x0 == 0) goto B24;
        _ = UI.CustomTextMesh.RectTransform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectOffset.left;
        _ = UnityEngine.RectOffset.right;
        if (x0 == 0) goto B24;
        _ = UnityEngine.RectTransform.rect;
        if (x23 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x0 == 0) goto B24;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B19;

    B21:
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.RectOffset.top;
        _ = UnityEngine.RectOffset.bottom;
        if (x20 == 0) goto B24;
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        TailCall(UnityEngine.RectTransform.SetSizeWithCurrentAnchors);

    B24:
        UnresolvedCall();
    }

    private void CheckClose(bool isHit)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);
    }

    public void Hide(bool useAnimation = true)
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w21 & (1UL << 0)) == 0) goto B17;
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B17:
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Extensions.GameObjectExtensions.RemoveComponentIfExists<object>);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B7;
        TouchController.SetHitTarget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();

    B6:
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B7:
        UnresolvedCall();
    }

    private void RemoveCanvas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Extensions.GameObjectExtensions.RemoveComponentIfExists<object>);

    B4:
        return;
    }

    private void SetCanvas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.GetComponentOrAdd<object>(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Canvas.set_overrideSorting(/* … */);
        if (x21 == 0) goto B8;
        _ = UnityEngine.Canvas.sortingLayerName;
        UnityEngine.Canvas.set_sortingLayerName(/* … */);
        _ = UnityEngine.Canvas.sortingOrder;
        UnityEngine.Canvas.set_sortingOrder(/* … */);
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.GetComponentOrAdd<object>(/* … */);
        _ = UnityEngine.Canvas.sortingLayerName;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.SetLayer(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(string text, bool needsCanvas = true, bool useShowAnimation = true)
    {
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);

    B3:
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B4:
        UnresolvedCall();
    }

    public void SetupFontAsset()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontDB);

    B2:
        UnresolvedCall();
    }

    public void Show(bool useAnimation = true)
    {
        UI.UIPartsCommonBalloon.SetCanvas(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);

    B5:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        UnresolvedCall();
    }

    public bool get_IsHide()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.CanvasGroup.blocksRaycasts;
        return Result();

    B2:
        UnresolvedCall();
    }

    protected RectTransform get_MainTextRt()
    {
        if (x0 == 0) goto B5;
        TailCall(TMPro.TMP_Text.get_rectTransform);

    B5:
        UnresolvedCall();
    }

}
