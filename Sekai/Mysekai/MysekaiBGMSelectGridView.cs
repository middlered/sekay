// Sekai.Mysekai.MysekaiBGMSelectGridView
namespace Sekai.Mysekai;

class MysekaiBGMSelectGridView
{
    public MysekaiBGMSelectGridView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>..ctor);
    }

    protected override void OnSelectionChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B9;
        if (x21 == 0) goto B24;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.GT) goto B11;

    B9:
        return;

    B10:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.LE) goto B9;

    B11:
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B19;
        goto B24;

    B18:
        CallIndirect(x8);
        if (x0 == 0) goto B24;

    B19:
        if (x0 == 0) goto B9;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B9;
        CallIndirect(x8);
        return;

    B24:
        UnresolvedCall();
    }

    protected override void SetupScroll(int itemCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.SetupScroll(/* … */);
        _ = Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.Scrollable;
        if (w0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.SetupScrollUnrestricted);

    B4:
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.SetupScrollClamped);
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
