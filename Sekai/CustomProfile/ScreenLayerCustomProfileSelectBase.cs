// Sekai.CustomProfile.ScreenLayerCustomProfileSelectBase
namespace Sekai.CustomProfile;

class ScreenLayerCustomProfileSelectBase
{
    public ScreenLayerCustomProfileSelectBase()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void Close()
    {
        TailCall(Sekai.CustomProfile.ScreenLayerCustomProfileSelectBase.CloseWindow);
    }

    protected void CloseWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B12;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public void OnClickBG()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnCompleteCloseTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B7:
        UnresolvedCall();
    }

    private void OnCompleteOpenTween()
    {
        TailCall(Unresolved);
    }

    protected void OpenWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B12;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public Action<SelectContentInfo> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<SelectContentInfo> value)
    {
        TailCall(Unresolved);
    }

}
