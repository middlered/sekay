// Sekai.Mysekai.MysekaiBGMSelectListCellCommonData
namespace Sekai.Mysekai;

class MysekaiBGMSelectListCellCommonData
{
    public MysekaiBGMSelectListCellCommonData(int recordId, string title, MysekaiMusicTrackType musicTrackType, string thumbnailAssetBundleName, string thumbnailFileName, bool isPlaying, bool isSelected, bool shouldShowJacket, Action<int> onSelected)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public MysekaiMusicTrackType get_MusicTrackType()
    {
        return Result();
    }

    public Action<int> get_OnSelected()
    {
        return Result();
    }

    public int get_RecordId()
    {
        return Result();
    }

    public bool get_ShouldShowJacket()
    {
        return Result();
    }

    public bool get_ShowsInSetting()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_ThumbnailAssetBundleName()
    {
        return Result();
    }

    public string get_ThumbnailFileName()
    {
        return Result();
    }

    public string get_Title()
    {
        return Result();
    }

}
