// Sekai.Mysekai.MysekaiBGMSelectGridCellDataGroup
namespace Sekai.Mysekai;

class MysekaiBGMSelectGridCellDataGroup
{
    public MysekaiBGMSelectGridCellDataGroup(MysekaiBGMSelectGridCellData[] cellDataList)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public MysekaiBGMSelectGridCellData[] get_CellDataList()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

}
