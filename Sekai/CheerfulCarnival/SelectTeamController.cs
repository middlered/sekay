// Sekai.CheerfulCarnival.SelectTeamController
namespace Sekai.CheerfulCarnival;

class SelectTeamController
{
    public SelectTeamController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DeselectAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public void Finalzie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B17;
        goto B5;

    B20:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B18;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B24:
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
    }

    public void Initialize(int eventId, string themeName, List<SelectTeamController.TeamViewInfo> teams)
    {
        // Generated implementations: 3, 436 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        if (x0 == 0) goto B50;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (x0 == 0) goto B50;

    B9:
        // cmp w23, w8
        if (ArmCondition.GE) goto B42;
        if (x8 == 0) goto B50;
        // cmp w23, w8
        if (ArmCondition.GE) goto B42;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x28 == 0) goto B50;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x20 == 0) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B50;
        // cmp x9, x8
        if (ArmCondition.NE) goto B50;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B50;
        if (x9 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B50;
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x27 == 0) goto B50;
        CheerfulCarnival.SelectTeamUnitView.Refresh(/* … */);
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if (x0 != 0) goto B9;
        goto B50;

    B42:

    B43:
        // cmp w20, w8
        if (ArmCondition.GE) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B50;
        if (x0 == 0) goto B50;
        // cmp w22, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        // cmp w22, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B43;

    B50:
        UnresolvedCall();

    B51:
        return;
    }

    public void PlayAnnounce()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public bool get_Interactable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_interactable);

    B5:
        UnresolvedCall();
    }

    public bool get_IsPlayingCutIn()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_Interactable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B5:
        UnresolvedCall();
    }

}
