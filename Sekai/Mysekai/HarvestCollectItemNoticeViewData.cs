// Sekai.Mysekai.HarvestCollectItemNoticeViewData
namespace Sekai.Mysekai;

class HarvestCollectItemNoticeViewData
{
    public HarvestCollectItemNoticeViewData()
    {
        TailCall(Sekai.Mysekai.NoticeViewDataBase..ctor);
    }

    public int get_GetCount()
    {
        return Result();
    }

    public string get_ImageAssetBundleName()
    {
        return Result();
    }

    public string get_ImageResourceName()
    {
        return Result();
    }

    public bool get_IsLimit()
    {
        return Result();
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public bool get_IsRare()
    {
        return Result();
    }

    public string get_ItemName()
    {
        return Result();
    }

    public void set_GetCount(int value)
    {
        return;
    }

    public void set_ImageAssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ImageResourceName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsLimit(bool value)
    {
        return;
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_IsRare(bool value)
    {
        return;
    }

    public void set_ItemName(string value)
    {
        TailCall(Unresolved);
    }

}
