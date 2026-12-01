// Sekai.TextureWipeController
namespace Sekai;

class TextureWipeController
{
    public TextureWipeController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.TextureWipeController.Initialize);
    }

    public void FadeIn(float duration, Vector2 position, Action onFinished)
    {
        // Generated implementations: 3, 200 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        TextureWipeController.Initialize(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B13;
        UnityEngine.Material.SetFloat(/* … */);
        TextureWipeController.SetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B13:
        UnresolvedCall();
    }

    public void FadeOut(float duration, Vector2 position, Action onFinished)
    {
        // Generated implementations: 3, 200 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        TextureWipeController.Initialize(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B13;
        UnityEngine.Material.SetFloat(/* … */);
        TextureWipeController.SetPosition(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B13:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnityEngine.Material.GetTexture(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x8
        // cmp x9, x8
        goto B13;

    B12:

    B13:
        UnresolvedCall();

    B14:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        if (x20 == 0) goto B24;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B21;

    B21:
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B23;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void Set(float scale, Vector2 position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        UnityEngine.Material.SetFloat(/* … */);
        TailCall(Sekai.TextureWipeController.SetPosition);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetColor(Color color)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetColor);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetMaskTexture(Texture maskTexture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B9;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B13;
        goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B13;

    B12:
        TailCall(UnityEngine.Material.SetTexture);

    B13:
        UnresolvedCall();
    }

    public void SetPosition(Vector2 position)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B10;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B10;

    B8:
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Material.SetFloat);

    B10:
        UnresolvedCall();
    }

}
