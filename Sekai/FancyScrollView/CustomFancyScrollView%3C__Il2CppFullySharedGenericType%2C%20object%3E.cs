// Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>
namespace Sekai.FancyScrollView;

class CustomFancyScrollView<__Il2CppFullySharedGenericType, object>
{
    protected CustomFancyScrollView()
    {
        TailCall(FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>..ctor);
    }

    private int GetFixedIndex(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (x20 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if (x9 != 0) goto B40;
        goto B8;

    B38:
        if (x20 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B30;

    B39:
        if (x9 == 0) goto B8;

    B40:

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B41;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w8, w19
        if (ArmCondition.GE) goto B20;

    B9:

    B10:
        return Result();

    B43:

    B30:
        CallIndirect(x8);
        // cmp w19, w8
        // cmp w19, #0
        return Result();

    B19:
        CallIndirect(x8);
        // cmp w8, w19
        if (ArmCondition.LT) goto B9;

    B20:
        if ((w19 & (1UL << 31)) == 0) goto B10;
        if (x19 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B32;

    B29:

    B32:
        CallIndirect(x8);
        return Result();

    B33:
        UnresolvedCall();
    }

    protected override void Initialize()
    {
        // Generated implementations: 2, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        goto B6;

    B14:
        UnresolvedCall();
    }

    private void OnClickLeftArrowButton(int index)
    {
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.GetFixedIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailJumpIndirect(x3);
    }

    private void OnClickRightArrowButton(int index)
    {
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.GetFixedIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailJumpIndirect(x3);
    }

    public virtual void SelectCell(int index)
    {
        if ((w1 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B29;
        if (x22 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.GE) goto B12;

    B10:
        return;

    B11:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.LT) goto B10;

    B12:
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.GetFixedIndex(/* … */);
        if (x0 == 0) goto B29;
        FancyScrollView.Scroller.ScrollTo(/* … */);
        if (x0 == 0) goto B29;
        // cmp w20, #0
        UI.CustomButton.SetActive(/* … */);
        // cmp w9, #0
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B33;

    B17:
        if (x23 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B32;

    B25:

    B32:
        CallIndirect(x8);
        // cmp w8, w20

    B33:
        if (x22 == 0) goto B29;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        return;

    B29:
        UnresolvedCall();
    }

    public virtual void SelectCellImmediate(int index)
    {
        if ((w1 & (1UL << 31)) != 0) goto B10;
        if (x0 == 0) goto B29;
        if (x22 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.GE) goto B12;

    B10:
        return;

    B11:
        CallIndirect(x8);
        // cmp w0, w20
        if (ArmCondition.LT) goto B10;

    B12:
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.GetFixedIndex(/* … */);
        if (x0 == 0) goto B29;
        FancyScrollView.Scroller.ScrollTo(/* … */);
        if (x0 == 0) goto B29;
        // cmp w20, #0
        UI.CustomButton.SetActive(/* … */);
        // cmp w9, #0
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B33;

    B17:
        if (x23 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B32;

    B25:

    B32:
        CallIndirect(x8);
        // cmp w8, w20

    B33:
        if (x22 == 0) goto B29;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B10;
        CallIndirect(x9);
        return;

    B29:
        UnresolvedCall();
    }

    public void SetActive(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetDraggable(bool enable)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetOnSelectionChanged(Action<int> onSelectionChanged)
    {
        TailCall(Unresolved);
    }

    public void UpdateData(IList<TItemData> items)
    {
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 == 0) goto B11;

    B9:
        return;

    B10:
        CallIndirect(x8);
        if (x21 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    private void UpdateSelection(int index)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B8;
        if (x9 == 0) goto B2;
        CallIndirect(x10);

    B2:
        CallIndirect(x9);

    B8:
        return;
    }

    public int get_CurrentIndex()
    {
        return Result();
    }

    protected void set_CurrentIndex(int value)
    {
        return;
    }

}
