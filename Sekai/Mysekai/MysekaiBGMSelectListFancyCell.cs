// Sekai.Mysekai.MysekaiBGMSelectListFancyCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectListFancyCell
{
    public MysekaiBGMSelectListFancyCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(FancyScrollView.FancyCell<__Il2CppFullySharedGenericType, object>..ctor);
    }

    private void Setup(MysekaiBGMSelectListCellData cellData)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public override void UpdateContent(MysekaiBGMSelectListCellData cellData)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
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
