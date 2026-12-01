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
        if (x8 == 0) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
