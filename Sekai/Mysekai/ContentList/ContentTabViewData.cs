// Sekai.Mysekai.ContentList.ContentTabViewData
namespace Sekai.Mysekai.ContentList;

class ContentTabViewData
{
    public ContentTabViewData(List<int> ids, string name, string assetbundleName, List<int> parentIds, UIPartsLeftTabListCellBase.ViewData[] subTabData, bool isSub = false)
    {
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public ContentTabViewData(int id, string name, string assetbundleName, int parentId, UIPartsLeftTabListCellBase.ViewData[] subTabData, bool isSub = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<UI.UIPartsLeftTabListCellBase.ViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_assetbundleName()
    {
        return Result();
    }

    public List<int> get_ids()
    {
        return Result();
    }

    public bool get_isMission()
    {
        return Result();
    }

    public string get_name()
    {
        return Result();
    }

    public List<int> get_parentIds()
    {
        return Result();
    }

    public void set_assetbundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ids(List<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_isMission(bool value)
    {
        return;
    }

    public void set_name(string value)
    {
        TailCall(Unresolved);
    }

    public void set_parentIds(List<int> value)
    {
        TailCall(Unresolved);
    }

}
