// Sekai.CustomProfile.IconShapeContentView
namespace Sekai.CustomProfile;

class IconShapeContentView
{
    public IconShapeContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    protected virtual void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.DisposeWaitOfFrame(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void OnValueChanged()
    {
        // Async MoveNext: 572 bytes, 34 blocks, 11 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Refresh(GenerateIconShapeData data)
    {
        if (x1 == 0) goto B4;
        CustomProfile.IconShapeContentView.set_MainAlpha(/* … */);
        CustomProfile.IconShapeContentView.set_MainColorId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(GenerateIconShapeData data, Sprite sprite, string assetBundleName)
    {
        UnresolvedCall();
        CustomProfile.IconShapeContentView.Refresh(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x19 == 0) goto B7;
        _ = UnityEngine.Sprite.rect;
        if (x21 == 0) goto B7;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.UI.Image.set_type(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        _ = UnityEngine.Sprite.rect;
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B2:
        UnresolvedCall();
    }

    public int get_DataId()
    {
        return Result();
    }

    public override bool get_Duplicatable()
    {
        return Result();
    }

    public override bool get_Editable()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B2:
        UnresolvedCall();
    }

    public float get_MainAlpha()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_MainColorId()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    private void set_DataId(int value)
    {
        return;
    }

    public override void set_Editable(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B2:
        UnresolvedCall();
    }

    public void set_MainAlpha(float value)
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void set_MainColorId(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x0 == 0) goto B10;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

}
