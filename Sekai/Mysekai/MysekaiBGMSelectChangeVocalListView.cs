// Sekai.Mysekai.MysekaiBGMSelectChangeVocalListView
namespace Sekai.Mysekai;

class MysekaiBGMSelectChangeVocalListView
{
    public MysekaiBGMSelectChangeVocalListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(FancyScrollView.FancyScrollRect<__Il2CppFullySharedGenericType>..ctor);
    }

    public void Setup(IList<MysekaiBGMSelectChangeVocalListCellData> cellDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        _ = FancyScrollView.FancyScrollRect<__Il2CppFullySharedGenericType, object>.Scroller;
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

    protected override GameObject get_CellPrefab()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_gameObject);

    B5:
        UnresolvedCall();
    }

    protected override float get_CellSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return Result();

    B6:
        _ = UnityEngine.RectTransform.rect;
        return Result();

    B7:
        UnresolvedCall();
    }

}
