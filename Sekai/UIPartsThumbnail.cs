// Sekai.UIPartsThumbnail
namespace Sekai;

class UIPartsThumbnail
{
    public UIPartsThumbnail()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearTexture()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.ClearTexture);

    B2:
        UnresolvedCall();
    }

    private float GetSize()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_localScale);

    B2:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public virtual void Load(string bundleName, string fileName, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError, LruAssetCacheGeneral<Object> lruCache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B4;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B4:
        UnresolvedCall();
    }

    public virtual UniTask LoadAsync(string bundleName, string fileName, CancellationToken ct, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError, LruAssetCacheGeneral<Object> lruCache)
    {
        // Async MoveNext: 892 bytes, 48 blocks, 18 conditional branches.
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UIPartsThumbnail.OnLoadSuccess x1
        // Generated implementations: 2, 904 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void OnLoadSuccess(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        // cmp w8, #8
        if (ArmCondition.NE) goto B33;
        if (w8 == 0) goto B33;
        if (x8 == 0) goto B16;
        // cmp x10, x9
        if (w8 == 0) goto B17;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B8:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B10:
        if (w8 == 0) goto B24;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        if (w8 != 0) goto B7;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B18:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        // cmp x9, x8
        if (x0 != 0) goto B27;
        goto B34;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B26:
        if (x0 == 0) goto B34;

    B27:
        _ = UnityEngine.Component.transform;
        if (x23 == 0) goto B34;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        if (x21 == 0) goto B34;
        CallIndirect(x9);
        CallIndirect(x9);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UIUtility.GetHoldedAspectScaleSize(/* … */);
        if (x22 == 0) goto B34;
        UnityEngine.Transform.set_localScale(/* … */);

    B33:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B34:
        UnresolvedCall();
    }

    public void ResetLoadingObject()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.ResetLoadingObject);

    B2:
        UnresolvedCall();
    }

    public void SetAlpha(float alpha)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void SetDisableCover(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetLabelType(UIPartsThumbnail.LabelType labelType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w20, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B18;
        goto B12;

    B10:
        if (x0 == 0) goto B18;

    B12:
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    public void SetNativeSize()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void SetQuantity(int num)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B4;
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetQuantityWithColor(int quantity, Color numberColor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.ColorUtility.ToHtmlStringRGB(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B4;
        CallIndirect(x9);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetSize(UIPartsThumbnail.Size size)
    {
        // cmp w1, #7
        if (ArmCondition.HI) goto B10;
        TailJumpIndirect(x10);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);

    B10:
        return;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);

    B19:
        UnresolvedCall();
    }

    public void SetSizeDelta(Vector2 size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    public Sequence ShowThumbnailWithEase(float duration, float delay, float startSizeMultiply = 1.2, UIPartsThumbnail.Size size = (UIPartsThumbnail.Size)4, Action onFinished)
    {
        // Generated implementations: 2, 168 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B12:
        UnresolvedCall();
    }

    public void Stretch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.Extensions.RectTransformExtensions.Stretch);
    }

    public void Unload()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public bool get_Enabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        return Result();

    B8:
        UnresolvedCall();
    }

    public CustomTextMesh get_InterText()
    {
        return Result();
    }

    public int get_ItemQuantity()
    {
        return Result();
    }

    public AssetManager.BundleElementLoadStatus get_LoadStatus()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public LruAssetCacheLoadingState get_LruCacheState()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.get_LruCacheState);

    B2:
        UnresolvedCall();
    }

    public bool get_PreserveAspect()
    {
        return Result();
    }

    public CustomRawImage get_ThumbnailImage()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    public bool get_VisibleInnerText()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B9:
        UnresolvedCall();
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void set_ItemQuantity(int value)
    {
        return;
    }

    public void set_PreserveAspect(bool value)
    {
        return;
    }

    public void set_VisibleInnerText(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

}
