// Sekai.StampCardPageChanger
namespace Sekai;

class StampCardPageChanger
{
    public StampCardPageChanger()
    {
        TailCall(Sekai.UI.PageChanger..ctor);
    }

    private bool CanEnableDrag()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        InputManager.CheckAndResetIntervalTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.CanTapByRootCanvas(/* … */);
        if (w0 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.LT) goto B14;
        UI.PageChanger.IsScrolling(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    protected override void CancelScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenManager.EnableTapScreen);

    B8:
        UnresolvedCall();
    }

    protected override void FinishedCellPositionUpdate(int targetPageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UI.PageChanger.SetPage(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        ScreenManager.EnableTapScreen(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public override void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        StampCardPageChanger.CanEnableDrag(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        InputManager.RegisterTouchControl(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        InputManager.FinishControlSelectable(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        InputManager.CancelLongPressCheck(/* … */);
        UI.PageChanger.InitByMode(/* … */);
        UI.PageChanger.Pause(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.PageChanger.IsScrolling(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B6;
        TailCall(Sekai.UI.PageChanger.OnDrag);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public override void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        InputManager.EnableTouchControl(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        InputManager.ReleaseTouchControl(/* … */);
        TailCall(Sekai.UI.PageChanger.OnEndDrag);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void OverridePageCellPrefab(PageChangerCell prefab)
    {
        TailCall(Unresolved);
    }

    public override void Scroll(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.PageChanger.IsScrolling(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.DisableTapScreen(/* … */);
        UI.PageChanger.ScrollCore(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    protected override void ShowPageScrollCell(int targetPageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w19
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
