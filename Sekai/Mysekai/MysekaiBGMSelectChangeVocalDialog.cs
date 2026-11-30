// Sekai.Mysekai.MysekaiBGMSelectChangeVocalDialog
namespace Sekai.Mysekai;

class MysekaiBGMSelectChangeVocalDialog
{
    public MysekaiBGMSelectChangeVocalDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(IList<MysekaiBGMSelectChangeVocalListCellData> cellDataList)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectChangeVocalListView.Setup);

    B2:
        UnresolvedCall();
    }

}
