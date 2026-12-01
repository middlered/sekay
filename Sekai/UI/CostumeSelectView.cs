// Sekai.UI.CostumeSelectView
namespace Sekai.UI;

class CostumeSelectView
{
    public CostumeSelectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateListView(UnityAction<int, int, GameObject> onCreateCell, int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B9:
        UnresolvedCall();
    }

    public void OnExit()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);
    }

    public void OnInit(CostumeSelectView.SelectViewData viewData)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x3 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x10);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B15;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.Transform.set_localScale);

    B15:
        UnresolvedCall();
    }

    public void OnStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    public void RefreshScroller(bool resetContentPosition = true)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
        UnresolvedCall();
    }

    public void UpdateSelectedCostumeInfo(SelectedCostumeView.ViewModel viewModel)
    {
        if (x21 == 0) goto B12;
        if (x1 == 0) goto B12;
        UI.SelectedCostumeView.SetThumbnail(/* … */);
        UI.SelectedCostumeView.SetThumbnail(/* … */);
        TailCall(Sekai.UI.SelectedCostumeView.SetThumbnail);

    B12:
        UnresolvedCall();
    }

}
