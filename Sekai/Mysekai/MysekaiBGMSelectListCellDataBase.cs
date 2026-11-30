// Sekai.Mysekai.MysekaiBGMSelectListCellDataBase
namespace Sekai.Mysekai;

class MysekaiBGMSelectListCellDataBase
{
    protected MysekaiBGMSelectListCellDataBase(MysekaiBGMSelectListCellCommonData commonData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void InvokeOnSelected()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public MysekaiBGMSelectListCellCommonData get_CommonData()
    {
        return Result();
    }

    public bool get_ShowsSpectrumAnalyzer()
    {
        if (x8 == 0) goto B4;
        if (w9 == 0) goto B3;
        // cmp w8, #0
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

}
