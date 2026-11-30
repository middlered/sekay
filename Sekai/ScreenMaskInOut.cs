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
        if (x0 == 0) goto B3;
        if (w8 == 0) goto B3;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B3:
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
        // Generated implementations: 2, 60 bytes total.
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

    B2:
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
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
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
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B24;
        goto B30;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B24:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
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
        goto B41;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B41;

    B35:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B41:
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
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
