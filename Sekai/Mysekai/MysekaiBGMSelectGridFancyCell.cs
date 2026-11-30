// Sekai.Mysekai.MysekaiBGMSelectGridFancyCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectGridFancyCell
{
    public MysekaiBGMSelectGridFancyCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(FancyScrollView.FancyCell<__Il2CppFullySharedGenericType, object>..ctor);
    }

    private void Setup(MysekaiBGMSelectGridCellDataGroup cellDataGroup)
    {
        if (x8 == 0) goto B14;
        if (x1 == 0) goto B12;
        goto B10;

    B3:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 != 0) goto B10;
        goto B14;

    B6:
        if (x9 == 0) goto B14;
        // cmp x10, x11
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B14;

    B10:
        // cmp x10, x9
        if (ArmCondition.LT) goto B6;
        goto B13;

    B12:
        // cmp w8, #0
        if (ArmCondition.GT) goto B14;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void UpdateContent(MysekaiBGMSelectGridCellDataGroup cellDataGroup)
    {
        TailCall(Sekai.Mysekai.MysekaiBGMSelectGridFancyCell.Setup);
    }

    public override void UpdatePosition(float position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

}
