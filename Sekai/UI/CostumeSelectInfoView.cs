// Sekai.UI.CostumeSelectInfoView
namespace Sekai.UI;

class CostumeSelectInfoView
{
    public CostumeSelectInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    private void Cancel()
    {
        if (x8 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        TailCall(Unresolved);

    B7:
        return;
    }

    private void CheckClose(Vector2 touchPoint)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.EventSystems.EventSystem.current;
        UnresolvedCall();
        CallConstructor<UnityEngine.EventSystems.PointerEventData>(/* … */);
        if (x21 == 0) goto B9;
        _ = UnityEngine.EventSystems.EventSystem.current;
        if (x0 == 0) goto B9;
        UnityEngine.EventSystems.EventSystem.RaycastAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        TailCall(Sekai.UI.CostumeSelectInfoView.Close);

    B9:
        UnresolvedCall();
    }

    public void Close()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.CostumeSelectInfoView.Play(/* … */);
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.CostumeSelectInfoView.SetBackPanel(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        _ = UnityEngine.RectTransform.rect;
        if (x19 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    private void Play(bool show)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B5:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        // cmp x9, x8
        if ((w21 & (1UL << 0)) == 0) goto B11;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B19;

    B10:
        if ((w21 & (1UL << 0)) != 0) goto B17;

    B11:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.rect;

    B19:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B14:
        UnresolvedCall();
    }

    private void SetBackPanel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B6:
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B17;
        ScreenManager.WorldToScreenPoint(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B17;
        ScreenManager.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B17;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B17;
        TailCall(UnityEngine.Transform.set_position);

    B17:
        UnresolvedCall();
    }

    private void SetContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        if (x1 == 0) goto B14;
        // cmp w9, w11
        if (ArmCondition.LO) goto B10;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B15;

    B10:
        // cmp w9, w11
        if (ArmCondition.LO) goto B12;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B12:
        // cmp w9, w11
        if (ArmCondition.LO) goto B14;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B20;

    B14:
        return;

    B15:
        if (x0 == 0) goto B25;
        UI.CostumeSelectColorContent.Setup(/* … */);
        if (x0 != 0) goto B23;
        goto B25;

    B18:
        if (x0 == 0) goto B25;
        UI.CostumeSelectReleaseConditionsContent.Setup(/* … */);
        goto B22;

    B20:
        if (x0 == 0) goto B25;
        UI.CostumeSelectReleaseConditionsContent.Setup(/* … */);

    B22:
        if (x0 == 0) goto B25;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private void SetShow(bool show)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Setup(CostumeSelectInfoView.ViewData data)
    {
        UnresolvedCall();
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.CostumeSelectInfoView.SetContent(/* … */);
        TailCall(Sekai.UI.CostumeSelectInfoView.Play);

    B4:
        UnresolvedCall();
    }

    private Vector2 get_HidePos()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B2:
        UnresolvedCall();
    }

    private Vector2 get_ShowPos()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

}
