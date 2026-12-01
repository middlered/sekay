// Sekai.UIPartsSelector
namespace Sekai;

class UIPartsSelector
{
    public UIPartsSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public int GetCellIndex(int selectedNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B8;

    B4:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B7;
        // cmp w10, w8
        if (ArmCondition.NE) goto B4;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsPageLast(int number)
    {
        // cmp w8, #0
        return Result();
    }

    public bool IsShowingSelectedCell(int selectedNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;

    B4:
        // cmp w9, w10
        if (ArmCondition.EQ) goto B6;
        // cmp w12, w10
        if (ArmCondition.NE) goto B4;

    B6:
        // cmp w11, w8
        return Result();

    B7:
        UnresolvedCall();
    }

    private void OnClickDeckSelectArrowLeft()
    {
        TailCall(Sekai.UIPartsSelector.UpdatePage);
    }

    private void OnClickDeckSelectArrowRight()
    {
        TailCall(Sekai.UIPartsSelector.UpdatePage);
    }

    private void OnClickDeckSelectorCell(int deckNum)
    {
        UIPartsSelector.UpdateSelector(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void SetCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    protected virtual void SetCell(int selectedNumber)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B20;

    B4:
        // cmp w1, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B20;
        UI.UIPartsSelectorCellBase<object>.SetView(/* … */);
        // cmp w24, #0
        CallIndirect(x9);
        // cmp w8, #0
        // cmp w24, #0
        UI.UIPartsSelectorCellBase<object>.ShowsLine(/* … */);
        if (x0 != 0) goto B4;

    B20:
        UnresolvedCall();

    B24:
        if (w9 == 0) goto B27;
        if (x1 == 0) goto B28;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (ArmCondition.GE) goto B16;
        goto B19;

    B27:
        UnresolvedCall();
        if (x1 != 0) goto B26;

    B28:
        if (w10 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (ArmCondition.LT) goto B19;

    B16:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        UI.UIPartsSelectorCellBase<object>.ShowsLine(/* … */);

    B19:
        return;
    }

    private void SetCells()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach);

    B4:
        UnresolvedCall();
    }

    public void SetInteractive(bool interactive)
    {
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void SetPage(int number)
    {
        // cmp w8, #0
        return;
    }

    public virtual void Setup(int defaultNumber, int totalCellCount, IEnumerable<UIPartsSelectorCell> cellList, bool isActiveArrow = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B6:
        System.Convert.ToInt32(/* … */);
        // cmp w0, #1
        if (x0 == 0) goto B11;
        // cmp w21, #1
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B11;
        // cmp w21, #1
        UI.CustomButton.SetActive(/* … */);
        UIPartsSelector.SetCallback(/* … */);
        UIPartsSelector.SetCells(/* … */);
        TailCall(Sekai.UIPartsSelector.UpdateSelector);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        goto B6;

    B11:
        UnresolvedCall();
    }

    protected virtual void SetupCount(int totalCellCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdatePage(int pageIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        System.Convert.ToInt32(/* … */);
        CP.MathUtility.Wrap(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        goto B4;

    B8:
        return;
    }

    public void UpdateSelector(int selectNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        // cmp w1, #0
        if (ArmCondition.GT) goto B19;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B5:
        if (w8 == 0) goto B14;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);

    B19:
        // cmp w8, #0
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;
    }

    protected virtual void UpdateViewPage()
    {
        return;
    }

    public Transform get_CellRoot()
    {
        return Result();
    }

    public Action<int> get_OnSelectCell()
    {
        return Result();
    }

    public Action get_OnUpdatePage()
    {
        return Result();
    }

    private int get__totalPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(System.Convert.ToInt32);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        goto B4;
    }

    protected void set_IsActiveArrow(bool value)
    {
        if (x0 == 0) goto B3;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    public void set_OnSelectCell(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdatePage(Action value)
    {
        TailCall(Unresolved);
    }

}
