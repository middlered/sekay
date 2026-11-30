// Sekai.Mysekai.MysekaiBGMSelectListViewController
namespace Sekai.Mysekai;

class MysekaiBGMSelectListViewController
{
    public MysekaiBGMSelectListViewController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearDataAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.ClearData(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.ClearData);

    B5:
        UnresolvedCall();
    }

    public void FocusToSelectedInGridView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.FocusToSelected);

    B4:
        UnresolvedCall();
    }

    public void FocusToSelectedInListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.FocusToSelected);

    B4:
        UnresolvedCall();
    }

    public void HideAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.Hide(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.Hide);

    B5:
        UnresolvedCall();
    }

    public void Setup(List<MysekaiBGMSelectGridCellDataGroup> gridCellDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.Show(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.UpdateData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B8:
        UnresolvedCall();
    }

    public void Setup(List<MysekaiBGMSelectListCellData> listCellDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.Show(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.MysekaiBGMSelectListViewBase<__Il2CppFullySharedGenericType>.UpdateData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetupEmptyText(IEnumerable<IMysekaiBGMSelectListFancyCellData> cellDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B4:
        UnresolvedCall();
    }

}
