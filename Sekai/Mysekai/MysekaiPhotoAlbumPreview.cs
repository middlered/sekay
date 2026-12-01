// Sekai.Mysekai.MysekaiPhotoAlbumPreview
namespace Sekai.Mysekai;

class MysekaiPhotoAlbumPreview
{
    public MysekaiPhotoAlbumPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<float, float> CalculateMoveMaxDimensions(Vector3 localScale, Rect rect, Canvas canvas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        _ = UnityEngine.Canvas.pixelRect;
        _ = UnityEngine.Canvas.scaleFactor;
        _ = UnityEngine.Canvas.pixelRect;
        _ = UnityEngine.Canvas.scaleFactor;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void FitTargetPositionInScreen()
    {
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.canvas;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Canvas.rootCanvas;
        Mysekai.MysekaiPhotoAlbumPreview.CalculateMoveMaxDimensions(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B13;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B13;
        // fcmp s11, s9
        // fcmp s11, s0
        // fcmp s10, s8
        // fcmp s10, s0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B13:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void MoveTarget(Vector2 delta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s9, s0
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPreview.FitTargetPositionInScreen);

    B11:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDrag(PointerEventData eventData)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPreview.MoveTarget);

    B5:
        UnresolvedCall();
    }

    private void OnPinchScale(PointerGestureData gestureData)
    {
        if (x1 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.PL) goto B10;
        return;

    B10:
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPreview.UpdateTargetScale);

    B6:
        UnresolvedCall();
    }

    public UniTask SetupAsync(int photoSeq)
    {
        // Async MoveNext: 1796 bytes, 100 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.EventSystemGestureListener.AddGestureHandler x1
        // Async call: Sekai.EventSystemGestureListener.ClearGestureHandler x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture x1
        // Async call: Sekai.UIPartsPhotoFramePreview.Setup x1
        // Async call: Sekai.UserDataManager.GetUserMysekaiPhoto x1
        // Async call: System.ArgumentNullException..ctor x1
        // Async call: UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener x2
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x2
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x2
        // Generated implementations: 2, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Show()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void UpdateTargetPosition(Vector2 position)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPreview.FitTargetPositionInScreen);

    B3:
        UnresolvedCall();
    }

    private void UpdateTargetScale(float deltaScale)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localScale;
        _ = ClientConfig.Mysekai.PhotoAlbumPreviewPinchScaleOffsetRate;
        _ = ClientConfig.Mysekai.PhotoAlbumPreviewMinPinchScale;
        _ = ClientConfig.Mysekai.PhotoAlbumPreviewMaxPinchScale;
        if (x0 == 0) goto B5;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B5;
        // fcmp s0, s12
        // fcmp s0, s11
        UnityEngine.Transform.set_localScale(/* … */);
        TailCall(Sekai.Mysekai.MysekaiPhotoAlbumPreview.FitTargetPositionInScreen);

    B5:
        UnresolvedCall();
    }

    private RectTransform get_TargetRectTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Graphic.get_rectTransform);

    B5:
        UnresolvedCall();
    }

}
