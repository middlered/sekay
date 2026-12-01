// Sekai.UI.UIPartsTabGroup
namespace Sekai.UI;

class UIPartsTabGroup
{
    public UIPartsTabGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyLineVisibility(int selectIndex)
    {
        UI.UIPartsTabGroup.IsActiveCell(/* … */);
        if (x8 == 0) goto B24;

    B2:
        // cmp w22, w9
        if (ArmCondition.LT) goto B5;
        goto B25;

    B4:
        if (x8 == 0) goto B24;

    B5:
        // cmp w21, w25
        if (ArmCondition.GE) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmn w8, #1
        if (ArmCondition.LT) goto B4;
        if (x8 == 0) goto B24;
        // cmp w21, w9
        if (ArmCondition.GE) goto B4;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B15:
        if (x8 == 0) goto B24;
        // cmp w21, w9
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B24;

    B21:
        // cmp w22, w10
        // cmp w22, w9
        if (ArmCondition.HS) goto B33;
        UI.UIPartsTabGroup.IsActiveCell(/* … */);
        if (x26 == 0) goto B24;
        // cmp w21, w25
        if (x8 != 0) goto B2;

    B24:
        UnresolvedCall();

    B25:
        if (w8 == 0) goto B32;

    B26:
        if (ArmCondition.MI) goto B32;
        UI.UIPartsTabGroup.IsActiveCell(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if (x8 == 0) goto B24;
        // cmp w19, w9
        if (ArmCondition.HS) goto B33;
        if (x8 == 0) goto B24;

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private int GetNextActiveCellIndex(int index)
    {
    B1:
        if (x8 == 0) goto B6;
        // cmp w19, w8
        if (ArmCondition.GE) goto B5;
        UI.UIPartsTabGroup.IsActiveCell(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private int GetPreviousActiveCellIndex(int index)
    {
    B1:
        if (ArmCondition.MI) goto B4;
        UI.UIPartsTabGroup.IsActiveCell(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B1;
        return Result();

    B4:
        return Result();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private bool IsActiveCell(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LE) goto B13;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnClickCell(int selectIndex)
    {
        UI.UIPartsTabGroup.SetupCell(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Refresh()
    {
        if (x8 == 0) goto B7;

    B2:
        // cmp w10, w9
        if (ArmCondition.GE) goto B8;
        if (x9 == 0) goto B7;
        // cmp w10, w11
        if (ArmCondition.HS) goto B9;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void RefreshLines()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        UI.UIPartsTabGroup.ApplyLineVisibility(/* … */);
        if (x8 == 0) goto B12;

    B6:
        // cmp w9, w10
        if (ArmCondition.GE) goto B3;
        if (x10 == 0) goto B12;
        // cmp w9, w11
        if (ArmCondition.GE) goto B3;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.UIPartsSelectorCellBase<object>.ShowsLine(/* … */);
        if (x8 != 0) goto B6;

    B12:
        UnresolvedCall();
    }

    private void SetCellCallback()
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;

    B4:
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w23, w9
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        UI.UIPartsSelectorCellBase<object>.SetCallback(/* … */);
        if (x8 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetCellViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B10;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
    }

    public void SetClickSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B8;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomButton.ChangeOtherSE(/* … */);
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public void SetSelectedIndex(int selectIndex)
    {
        TailCall(Sekai.UI.UIPartsTabGroup.SetupCell);
    }

    public void SetSelectedIndexWithoutCallback(int selectIndex)
    {
        return;
    }

    public void Setup(UIPartsSelectorCell.ViewData[] tabDataList, UIPartsSelectorCell[] selectorCells)
    {
        UnresolvedCall();
        UnresolvedCall();
        UI.UIPartsTabGroup.SetCellCallback(/* … */);
        TailCall(Sekai.UI.UIPartsTabGroup.SetupCell);
    }

    public void Setup(int defaultIndex)
    {
        UI.UIPartsTabGroup.SetCellViewData(/* … */);
        UI.UIPartsTabGroup.SetCellCallback(/* … */);
        TailCall(Sekai.UI.UIPartsTabGroup.SetupCell);
    }

    public void Setup(int defaultIndex, UIPartsSelectorCell.ViewData[] tabDataList)
    {
        UnresolvedCall();
        UI.UIPartsTabGroup.SetCellCallback(/* … */);
        TailCall(Sekai.UI.UIPartsTabGroup.SetupCell);
    }

    private void SetupCell(int selectIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B3:
        return;

    B29:
        if (x9 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B25:
        if (x12 == 0) goto B21;
        // cmp w11, #0
        if (ArmCondition.NE) goto B25;

    B33:
        UI.UIPartsTabGroup.ApplyLineVisibility(/* … */);
        if (x8 == 0) goto B21;

    B16:
        // cmp w10, w9
        if (ArmCondition.GE) goto B3;
        if (x9 == 0) goto B21;
        // cmp w10, w11
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 != 0) goto B16;

    B21:
        UnresolvedCall();
    }

    public void SetupReuseOrCreate(int defaultIndex, UIPartsSelectorCell.ViewData[] tabDataArray)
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
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B5:
        if (w8 == 0) goto B40;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B18;

    B11:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B14:
        if (w8 == 0) goto B44;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B45;

    B16:
        if (w8 == 0) goto B46;

    B17:

    B18:
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B21:
        // cmp w19, w8
        if (ArmCondition.GE) goto B27;
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        // cmp w19, w23
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B21;
        goto B36;

    B27:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B36;
        if (x8 == 0) goto B36;

    B30:
        // cmp w26, w8
        if (ArmCondition.GE) goto B37;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B30;

    B36:
        UnresolvedCall();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        UI.UIPartsTabGroup.SetCellCallback(/* … */);
        TailCall(Sekai.UI.UIPartsTabGroup.SetupCell);

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B46:
        UnresolvedCall();
        goto B17;
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void ShowCover(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public UIPartsSelectorCell get_CurrentCell()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w10
        if (ArmCondition.HS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public int get_CurrentSelectedIndex()
    {
        return Result();
    }

    public Action<int> get_OnSelectCell()
    {
        return Result();
    }

    public UIPartsSelectorCell[] get_SelectorCells()
    {
        return Result();
    }

    private void set_CurrentSelectedIndex(int value)
    {
        return;
    }

    public void set_OnSelectCell(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
