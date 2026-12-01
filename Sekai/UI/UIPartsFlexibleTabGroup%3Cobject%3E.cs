// Sekai.UI.UIPartsFlexibleTabGroup<object>
namespace Sekai.UI;

class UIPartsFlexibleTabGroup<object>
{
    protected UIPartsFlexibleTabGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateCells(TViewData[] cellDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SRF.SRFTransformExtensions.DestroyChildren(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B10;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public UIPartsSelectorCellBase<TViewData> GetCurrentCell()
    {
        if (x0 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public void MoveNextTab()
    {
        if (x8 == 0) goto B4;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        UI.UIPartsFlexibleTabGroup<object>.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void MovePrevTab()
    {
        if (x8 == 0) goto B4;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s1
        UI.UIPartsFlexibleTabGroup<object>.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickCell(int selectIndex)
    {
        UI.UIPartsFlexibleTabGroup<object>.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void OnSelected(int index)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void Refresh()
    {
        if (x0 == 0) goto B7;

    B2:
        // cmp x21, x8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        // cmp x21, x9
        if (ArmCondition.HS) goto B9;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetCellCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<UI.UIPartsFlexibleTabGroup.<>c__DisplayClass21_0<object>>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B11;
        UI.UIPartsSelectorCellBase<object>.SetCallback(/* … */);
        if (x8 != 0) goto B4;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    public void SetSelectedIndex(int selectIndex)
    {
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x8 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.LT) goto B8;

    B17:
        if (x12 == 0) goto B13;
        // cmp w11, w10
        if (x13 == 0) goto B13;
        // cmp w10, w13
        // ccmp w11, w10, #4, ne
        // cmp w9, w10
        if (ArmCondition.NE) goto B17;

    B8:
        if (ArmCondition.LT) goto B12;
        // cmp w10, w9
        if (ArmCondition.HS) goto B14;
        if (x8 == 0) goto B13;

    B12:
        TailCall(Sekai.UI.UIPartsFlexibleTabGroup<object>.Refresh);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void Setup(int defaultIndex, TViewData[] cellDataList)
    {
        UnresolvedCall();
        UI.UIPartsFlexibleTabGroup<object>.CreateCells(/* … */);
        UI.UIPartsFlexibleTabGroup<object>.SetCellCallback(/* … */);
        UI.UIPartsFlexibleTabGroup<object>.SetSelectedIndex(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void ShowCover(bool isShow)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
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

    private void set_CurrentSelectedIndex(int value)
    {
        return;
    }

    public void set_OnSelectCell(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
