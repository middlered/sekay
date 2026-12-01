// Sekai.Menu.ScreenLayerCardViewer
namespace Sekai.Menu;

class ScreenLayerCardViewer
{
    public ScreenLayerCardViewer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void AlphaCanvasGroup(CanvasGroup canvasGroup, float endValue, TweenCallback onComplete)
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        Menu.ScreenLayerCardViewer.KillAlphaCanvasGroupAnimation(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.CanvasGroup.alpha;
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetId<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B8:
        UnresolvedCall();
    }

    private float CalcMinScale()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B6:
        if (x8 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, s1
        return Result();

    B11:
        UnresolvedCall();
    }

    private Vector2 CalcMoveValue(PointerEventData eventData, bool isInputEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B12;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, x19
        if (ArmCondition.EQ) goto B19;
        if (x0 != 0) goto B4;

    B12:
        UnresolvedCall();

    B13:
        if ((w20 & (1UL << 0)) != 0) goto B36;
        if (x19 == 0) goto B12;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B30;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B29;
        CallConstructor<System.Collections.Generic.KeyValuePair<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B29:

    B30:
        return Result();
    }

    private void ClampCardPosition()
    {
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.canvas;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Canvas.rootCanvas;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B55;
        _ = UnityEngine.Canvas.pixelRect;
        _ = UnityEngine.Canvas.scaleFactor;
        _ = UnityEngine.Canvas.pixelRect;
        _ = UnityEngine.Canvas.scaleFactor;
        // fcmp s12, #0.0
        if (ArmCondition.PL) goto B15;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B55;

    B13:

    B14:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        goto B26;

    B15:
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, s12
        if (ArmCondition.LE) goto B26;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B45;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B55;
        goto B14;

    B26:
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B33;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B55;

    B32:
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B33:
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B44;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s1, #0.0
        if (ArmCondition.LE) goto B50;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 != 0) goto B32;
        goto B55;

    B44:
        return;

    B45:
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B55;
        goto B13;

    B50:
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B55;
        goto B32;

    B55:
        UnresolvedCall();
    }

    private void HideUI(bool isAnim = true)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.AlphaCanvasGroup);
    }

    private IEnumerator Initialize(string assetBundleName, string fileName, string displayText)
    {
        // Generated implementations: 6, 1688 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void KillAlphaCanvasGroupAnimation(CanvasGroup canvasGroup, bool callCompleteCallback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B4;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w9 == 0) goto B12;
        TailCall(DG.Tweening.DOTween.Kill);

    B12:
        UnresolvedCall();
        TailCall(DG.Tweening.DOTween.Kill);

    B4:
        UnresolvedCall();
    }

    protected virtual void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B5;
        Menu.ScreenLayerCardViewer.CalcMoveValue(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.OnMove);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 == 0) goto B10;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B3:
        if (x1 == 0) goto B12;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;
        // cmp x10, x8
        if (ArmCondition.NE) goto B13;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayer.ScreenBootDone(/* … */);
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    protected virtual void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B5;
        Menu.ScreenLayerCardViewer.CalcMoveValue(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.OnMove);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected virtual void OnEndDrag(PointerEventData eventData)
    {
        TailCall(Sekai.Menu.ScreenLayerCardViewer.CalcMoveValue);
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if (x8 == 0) goto B2;
        Menu.ScreenLayerCardViewer.Initialize(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B2:
        UnresolvedCall();
    }

    private void OnInputAction(PointerEventData eventData, bool isInputEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B5;
        Menu.ScreenLayerCardViewer.CalcMoveValue(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.OnMove);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnMove(Vector2 move)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B18:
        // fcmp s9, s0
        if (ArmCondition.EQ) goto B22;

    B5:
        if (x0 == 0) goto B15;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.localScale;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B10;
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;

    B10:
        if (x0 == 0) goto B15;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B19:
        TailCall(Sekai.Menu.ScreenLayerCardViewer.ClampCardPosition);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B21:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.NE) goto B5;

    B22:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnMoveCasePinchInOut(Vector2 prevPos, Vector2 prevScale, PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B12;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B12;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnPinchScale(PointerGestureData data)
    {
        if (x1 == 0) goto B23;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B3;
        return;

    B3:
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.localScale;
        // fcmp s12, s0
        if (ArmCondition.LE) goto B15;
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B23;
        goto B28;

    B15:
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.localScale;
        _ = ClientConfig.Archive.CardViewPinchOutMaxScale;
        // fcmp s12, s0
        if (ArmCondition.LE) goto B22;
        if (x0 == 0) goto B23;
        _ = UnityEngine.UI.Graphic.rectTransform;
        _ = ClientConfig.Archive.CardViewPinchOutMaxScale;
        _ = ClientConfig.Archive.CardViewPinchOutMaxScale;
        if (x20 == 0) goto B23;

    B28:
        UnityEngine.Transform.set_localScale(/* … */);

    B22:
        Menu.ScreenLayerCardViewer.OnMoveCasePinchInOut(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.ClampCardPosition);

    B23:
        UnresolvedCall();
    }

    protected virtual void OnPointerClick()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Menu.ScreenLayerCardViewer.UIFadeOut);

    B2:
        TailCall(Sekai.Menu.ScreenLayerCardViewer.UIFadeIn);
    }

    protected virtual void OnPointerDown(PointerEventData eventData)
    {
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.Input.touches;
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B8;
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Input.touches;
        if (x0 == 0) goto B7;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        _ = UnityEngine.Touch.position;

    B6:
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected virtual void OnPointerUp(PointerEventData eventData)
    {
        _ = UnityEngine.Input.touchCount;
        // cmp w0, #1
        if (ArmCondition.GT) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.EventSystemGestureListener.RemoveGestureHandler);

    B7:
        UnresolvedCall();
    }

    private void ShowUI(bool isAnim = true)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.AlphaCanvasGroup);

    B5:
        UnresolvedCall();
    }

    public void TweenKill()
    {
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        TailCall(Sekai.HeaderUtility.ShowBackUIScreen);
    }

    private void UIFadeIn()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HeaderUtility.ShowBackUIScreen(/* … */);
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Menu.ScreenLayerCardViewer.ShowUI);
    }

    private void UIFadeOut()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        HeaderUtility.HideBackUIScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(Sekai.Menu.ScreenLayerCardViewer.AlphaCanvasGroup);
    }

    public Action get_OnBackKey()
    {
        return Result();
    }

    private bool get_showsUI()
    {
        return Result();
    }

    public void set_OnBackKey(Action value)
    {
        TailCall(Unresolved);
    }

    private void set_showsUI(bool value)
    {
        return;
    }

}
