// Sekai.UI.UIPartsLeftTabListController
namespace Sekai.UI;

class UIPartsLeftTabListController
{
    public UIPartsLeftTabListController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTaskVoid CheckTapAsync(CancellationToken token)
    {
        // Async MoveNext: 2152 bytes, 148 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x2
        // Async call: Sekai.UI.UIPartsLeftTabListController.HideSubTabList x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.Camera.ScreenPointToRay x1
        // Async call: UnityEngine.Camera.get_main x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.Input.GetMouseButtonDown x1
        // Async call: UnityEngine.Input.GetMouseButtonUp x1
        // Async call: UnityEngine.Input.GetTouch x1
        // Async call: UnityEngine.Object.GetInstanceID x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Physics2D.Raycast x1
        // Async call: UnityEngine.RaycastHit2D.get_collider x2
        // Async call: UnityEngine.Touch.get_position x1
        // Generated implementations: 2, 2164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UIPartsLeftTabListCellBase.ViewData GetMainCellViewData(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B10:
        return Result();

    B7:
        UnresolvedCall();
    }

    private UIPartsLeftTabListCellBase.ViewData GetSelectedTabViewData(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B4:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void HideSubTabList()
    {
        // Generated implementations: 3, 160 bytes total.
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
        if (x20 == 0) goto B35;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B7:
        // cmp w8, #2
        if (ArmCondition.HS) goto B9;

    B8:
        return;

    B9:
        if (x0 == 0) goto B44;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B44:
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        // cmp w10, #1
        if (ArmCondition.LT) goto B50;

    B48:
        if (x11 == 0) goto B35;
        if (ArmCondition.NE) goto B48;

    B50:
        if (x0 == 0) goto B35;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B53;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B54;
        goto B35;

    B53:
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B54:
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x22 == 0) goto B35;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B32;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B32:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B35:
        UnresolvedCall();
    }

    private void InitSubTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B26;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B26:
        if (x0 == 0) goto B21;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        UnresolvedCall();
    }

    public void Initialize(UIPartsLeftTabListCellBase.ViewData[] datas, UIPartsLeftTabListCellBase.ViewData selectData, bool showSubTabList = true)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UI.UIPartsLeftTabListController.InitSubTab(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnresolvedCall();
        UI.UIPartsLeftTabListController.GetMainCellViewData(/* … */);
        if (x22 == 0) goto B12;
        CallIndirect(x9);
        UI.UIPartsLeftTabListController.OnSelect(/* … */);
        if (w9 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B12;
        TouchController.SetHitTarget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B2:
        return;
    }

    private void OnSelect(UIPartsLeftTabListCellBase.ViewData data, bool showSubTabList = true)
    {
        if (w8 == 0) goto B5;
        UI.UIPartsLeftTabListController.HideSubTabList(/* … */);
        if (x20 == 0) goto B14;
        UI.UIPartsLeftTabListCellBase.ViewData.ContainsSubData(/* … */);
        if (w0 == 0) goto B5;
        UI.UIPartsLeftTabListController.GetSelectedTabViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        TailJumpIndirect(x3);

    B5:
        UI.UIPartsLeftTabListController.GetSelectedTabViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        if (x20 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B12:
        return;

    B13:
        TailCall(Sekai.UI.UIPartsLeftTabListController.SetupSubTabList);

    B14:
        UnresolvedCall();
    }

    private void OnSelectSub(UIPartsLeftTabListCellBase.ViewData data, UIPartsLeftTabListCellBase.ViewData subData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B16;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        TailCall(Sekai.UI.UIPartsLeftTabListController.HideSubTabList);

    B13:
        UnresolvedCall();
    }

    private void OnTap(bool isHit)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.UI.UIPartsLeftTabListController.HideSubTabList);
    }

    public void RefreshAllItem()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
        UnresolvedCall();
    }

    public void RefreshViewDataList()
    {
        TailCall(Sekai.UI.UIPartsLeftTabListController.InitSubTab);
    }

    public void SelectSub(UIPartsLeftTabListCellBase.ViewData data, UIPartsLeftTabListCellBase.ViewData subData)
    {
        TailCall(Sekai.UI.UIPartsLeftTabListController.OnSelectSub);
    }

    private void SetActiveSubTabList(bool isActive)
    {
        if (w1 == 0) goto B2;
        // cmp w8, #0

    B2:
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetDisplayingSubTab(bool isActive)
    {
        if (w1 == 0) goto B2;
        // cmp w8, #0

    B2:
        if (x0 == 0) goto B6;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void SetExpansionOpenDelay()
    {
        return;
    }

    private void SetupSubTabList(UIPartsLeftTabListCellBase.ViewData data, bool showSubTabList = true)
    {
        // Generated implementations: 4, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B39;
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

    B39:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;

    B43:
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (w8 == 0) goto B48;
        if (x1 != 0) goto B50;
        goto B14;

    B48:
        UnresolvedCall();
        if (x1 != 0) goto B50;

    B14:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B33;
        // cmp w8, #0
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B33;
        CallIndirect(x9);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (w20 == 0) goto B28;
        UI.UIPartsLeftTabListController.ShowSubTabList(/* … */);
        goto B55;

    B28:
        UI.UIPartsLeftTabListController.OnSelectSub(/* … */);
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);

    B55:
        return;

    B33:
        UnresolvedCall();
    }

    private void ShowSubTabList()
    {
        // Generated implementations: 4, 276 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B46;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;

    B37:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B12:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        // cmp x9, x8
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B41;
        goto B30;

    B40:
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B41:
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x22 == 0) goto B30;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B30;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B26;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B26:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnStart<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();

    B46:
        return;

    B30:
        UnresolvedCall();
    }

    public Action<UIPartsLeftTabListCellBase.ViewData> get_OnSelectCell()
    {
        return Result();
    }

    public float get_OpenDelay()
    {
        return Result();
    }

    public void set_OnSelectCell(Action<UIPartsLeftTabListCellBase.ViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OpenDelay(float value)
    {
        return;
    }

}
