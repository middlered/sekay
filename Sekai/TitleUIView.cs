// Sekai.TitleUIView
namespace Sekai;

class TitleUIView
{
    public TitleUIView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void FadeOutUILayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B14;
        TweenBase.Refresh(/* … */);
        return;

    B9:
        UnresolvedCall();
        goto B29;

    B10:
        UnresolvedCall();
        goto B29;

    B11:
        UnresolvedCall();
        goto B29;

    B12:
        UnresolvedCall();
        goto B29;

    B13:
        UnresolvedCall();
        goto B29;

    B14:
        UnresolvedCall();
        goto B29;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogException(/* … */);
        return;

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FinishUILayerAnimation()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void HideCover()
    {
        // Generated implementations: 3, 144 bytes total.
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
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);
    }

    public void InitUILayerAnimation()
    {
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.TweenBase.Refresh);

    B7:
        UnresolvedCall();
    }

    private void OnClickAppLovinDebugButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(AppLovinManager.DisplayMeditationDebugger);

    B4:
        UnresolvedCall();
    }

    private void OnClickMenuButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickMysekaiTutorialFinishUserResetButton()
    {
        // cmp w8, #3
        if (ArmCondition.LT) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    private void OnClickRewardAdDisplayButton()
    {
        // Generated implementations: 2, 364 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B8;

    B2:
        if (x20 == 0) goto B9;

    B3:
        if (w8 == 0) goto B12;

    B4:
        if (x21 == 0) goto B13;

    B5:
        if (x19 == 0) goto B16;

    B6:
        TailCall(AppLovinManager.LoadAd);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B16:
        UnresolvedCall();
    }

    private void OnClickTitleButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickTutorialFinishUserResetButton()
    {
        // cmp w8, #3
        if (ArmCondition.LT) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    private void OnClickUserResetButton()
    {
        // cmp w8, #3
        if (ArmCondition.LT) goto B3;
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public void Setup(string version, string installId)
    {
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        TitleUIView.SetupListeners(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B15:
        UnresolvedCall();
    }

    public void SetupListeners()
    {
        // Generated implementations: 1, 108 bytes total.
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
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B9:
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = UserAccountManager.Exists;
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
    }

    public void StartUILayerAnimation()
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public bool get_EnableTapStart()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B2:
        UnresolvedCall();
    }

    public Action get_OnClickMenu()
    {
        return Result();
    }

    public Action get_OnClickResetUser()
    {
        return Result();
    }

    public Action get_OnClickResetUserMysekaiTutorialFinished()
    {
        return Result();
    }

    public Action get_OnClickResetUserTutorialFinished()
    {
        return Result();
    }

    public Action get_OnClickStart()
    {
        return Result();
    }

    public void set_EnableTapStart(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    public void set_OnClickMenu(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickResetUser(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickResetUserMysekaiTutorialFinished(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickResetUserTutorialFinished(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickStart(Action value)
    {
        TailCall(Unresolved);
    }

}
