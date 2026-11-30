// Sekai.Mysekai.ToolScrollView
namespace Sekai.Mysekai;

class ToolScrollView
{
    public ToolScrollView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SelectCell(int index)
    {
        Mysekai.ToolScrollView.TryScrollTo(/* … */);
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    public void SelectCell(int index, bool skipAnimation = false)
    {
        if ((w2 & (1UL << 0)) == 0) goto B4;
        Mysekai.ToolScrollView.TryScrollTo(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B8;
        goto B7;

    B4:
        Mysekai.ToolScrollView.TryScrollTo(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B8;

    B7:
        CallIndirect(x9);

    B8:
        return;
    }

    private void SelectCellInternal(int index, float scrollAnimationTime)
    {
        Mysekai.ToolScrollView.TryScrollTo(/* … */);
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    public void SetSelectionChanged(Action<int> callback)
    {
        TailCall(Unresolved);
    }

    public bool TryScrollTo(int index)
    {
        TailCall(Sekai.Mysekai.ToolScrollView.TryScrollTo);
    }

    public bool TryScrollTo(int index, float scrollAnimationTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B18;
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B19;
        // cmp w9, w19
        if (ArmCondition.EQ) goto B15;
        CallIndirect(x9);
        if (x8 == 0) goto B15;
        CallIndirect(x9);

    B15:
        if (x0 == 0) goto B19;
        FancyScrollView.Scroller.ScrollTo(/* … */);
        return Result();

    B17:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B9;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public void UpdateData(IList<ToolDataModel> items)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B10;

    B8:
        return;

    B9:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    protected override void UpdatePosition(float position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>.UpdatePosition(/* … */);
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B4:
        // fcmp s0, s1
        if ((w21 & (1UL << 31)) != 0) goto B12;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B12;
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B16;

    B12:
        return;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B14:
        UnresolvedCall();
        goto B4;

    B15:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B12;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B22;
        // cmp w9, w21
        if (ArmCondition.EQ) goto B12;
        CallIndirect(x9);
        if (x8 == 0) goto B12;
        CallIndirect(x9);
        return;

    B22:
        UnresolvedCall();
    }

    private void UpdateSelection(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.EQ) goto B6;
        CallIndirect(x9);
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override GameObject get_CellPrefab()
    {
        return Result();
    }

    public Action<int> get__onClickToolIcon()
    {
        return Result();
    }

    private Action<int> get__onSelectionChanged()
    {
        return Result();
    }

    public void set__onClickToolIcon(Action<int> value)
    {
        TailCall(Unresolved);
    }

    private void set__onSelectionChanged(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
