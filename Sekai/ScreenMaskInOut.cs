// Sekai.ScreenMaskInOut
namespace Sekai;

class ScreenMaskInOut
{
    public ScreenMaskInOut()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Destory()
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B7:
        return;
    }

    private void OnFinishedMask()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B3:
        UnresolvedCall();
    }

    public override void Play(Action callback)
    {
        // Generated implementations: 2, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B7:
        UnresolvedCall();
    }

    public override void SetValue(float start, float target)
    {
        if (x0 == 0) goto B2;
        ScreenLayerMask.set_Weight(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(GameObject obj, Texture2D maskTexture, Rect uv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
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

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B40;
        UnityEngine.UI.Mask.set_showMaskGraphic(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B51;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B40;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.UI.RawImage.set_uvRect(/* … */);
        if (w9 == 0) goto B54;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B55;
        goto B30;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B55:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x23 == 0) goto B40;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B40;
        CallIndirect(x9);

    B30:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B35;
        goto B61;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B61;

    B35:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B61:
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;
        ScreenLayerMask.set_Weight(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    private IEnumerator play()
    {
        // Generated implementations: 6, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
