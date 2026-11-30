// Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>
namespace Sekai.Mysekai;

class MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>
{
    protected MysekaiBGMSelectListViewBase()
    {
        TailCall(FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>..ctor);
    }

    public void ClearData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.UpdateData);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;
    }

    public void FocusToCenter()
    {
        return;
    }

    public void FocusToSelected()
    {
        _ = Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.MaxScrollPosition;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B25;
        if (x19 == 0) goto B30;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (x22 == 0) goto B12;

    B7:
        if (x21 != 0) goto B22;
        goto B30;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B14:
        if ((w9 & (1UL << 0)) == 0) goto B28;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x21 == 0) goto B30;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B25;
        if (x8 == 0) goto B30;
        FancyScrollView.Scroller.set_Position(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B27:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B30:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        FancyScrollView.FancyScrollView<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = FancyScrollView.Scroller.ViewportSize;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = FancyScrollView.Scroller.ViewportSize;
        if (x19 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewContext.Setup);

    B9:
        UnresolvedCall();
    }

    public void JumpTo(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(FancyScrollView.Scroller.JumpTo);

    B2:
        UnresolvedCall();
    }

    protected virtual void SetupScroll(int itemCount)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    protected void SetupScrollClamped()
    {
        if (x0 == 0) goto B3;
        FancyScrollView.Scroller.set_Position(/* … */);
        if (x0 == 0) goto B3;
        _ = FancyScrollView.Scroller.ViewportSize;
        return;

    B3:
        UnresolvedCall();
    }

    protected void SetupScrollUnrestricted()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void UpdateData(IList<T> cellDataList)
    {
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private float get_MaxScrollPosition()
    {
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B11;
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
        if (x0 == 0) goto B11;

    B9:
        // fcmp s0, s2
        _ = FancyScrollView.Scroller.ViewportSize;
        return Result();

    B10:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    private float get_NormalizedPaddingTop()
    {
        if (x0 == 0) goto B2;
        _ = FancyScrollView.Scroller.ViewportSize;
        return Result();

    B2:
        UnresolvedCall();
    }

    private float get_ScrollLength()
    {
        // fcmp s0, s2
        return Result();
    }

    protected bool get_Scrollable()
    {
        _ = Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.MaxScrollPosition;
        // fcmp s0, #0.0
        return Result();
    }

}
