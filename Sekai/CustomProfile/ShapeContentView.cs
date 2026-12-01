// Sekai.CustomProfile.ShapeContentView
namespace Sekai.CustomProfile;

class ShapeContentView
{
    public ShapeContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    private void LateUpdate()
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.sizeDelta;
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B8;
        // fcmp s0, s10
        // fcmp s0, #0.0
        // fcmp s1, #0.0
        return;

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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Refresh(GenerateShapeData data)
    {
        if (x1 == 0) goto B4;
        CustomProfile.ShapeContentView.set_MainAlpha(/* … */);
        CustomProfile.ShapeContentView.set_OutlineAlpha(/* … */);
        CustomProfile.ShapeContentView.set_MainColorId(/* … */);
        CustomProfile.ShapeContentView.set_OutlineColorId(/* … */);
        CustomProfile.ShapeContentView.set_OutlineSize(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(GenerateShapeData data, Sprite sprite)
    {
        CustomProfile.ShapeContentView.Refresh(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x20 == 0) goto B6;
        _ = UnityEngine.Sprite.rect;
        if (x21 == 0) goto B6;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.UI.Image.set_type(/* … */);
        TailCall(Sekai.CustomProfile.ShapeContentView.LateUpdate);

    B6:
        UnresolvedCall();
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B5:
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
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B5:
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

    public float get_OutlineAlpha()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_OutlineColorId()
    {
        return Result();
    }

    public float get_OutlineSize()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void set_DataId(int value)
    {
        return;
    }

    public override void set_Editable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    public void set_MainAlpha(float value)
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void set_OutlineAlpha(float value)
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void set_OutlineColorId(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x8 == 0) goto B8;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        CustomProfile.CustomProfileUtility.GetColorFromColorId(/* … */);
        if (x8 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    public void set_OutlineSize(float value)
    {
        if (x8 == 0) goto B4;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

}
