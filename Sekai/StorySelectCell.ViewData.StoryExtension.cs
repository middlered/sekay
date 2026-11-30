// Sekai.StorySelectCell.ViewData.StoryExtension
namespace Sekai;

class StorySelectCell.ViewData.StoryExtension
{
    public StoryExtension()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public int get_AndReleaseConditionId()
    {
        return Result();
    }

    public Nullable<int> get_ChapterNo()
    {
        return Result();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public bool get_ContainsUnreadStory()
    {
        return Result();
    }

    public UnitEpisodeCategoryType get_EpisodeCategoryType()
    {
        return Result();
    }

    public string get_EpisodeNoLabel()
    {
        return Result();
    }

    public bool get_IsMultipleConditions()
    {
        // cmp w8, #1
        return Result();
    }

    public bool get_IsWorldBloomCell()
    {
        return Result();
    }

    public MasterReleaseCondition get_MasterReleaseConditionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterDataManager.GetMasterReleaseCondition);

    B4:
        UnresolvedCall();
    }

    public string get_ScreenBundleName()
    {
        return Result();
    }

    public string get_StoryBannerName()
    {
        return Result();
    }

    public string get_StoryTitle()
    {
        return Result();
    }

    public void set_AndReleaseConditionId(int value)
    {
        return;
    }

    public void set_ChapterNo(Nullable<int> value)
    {
        return;
    }

    public void set_CharacterId(int value)
    {
        return;
    }

    public void set_ContainsUnreadStory(bool value)
    {
        return;
    }

    public void set_EpisodeCategoryType(UnitEpisodeCategoryType value)
    {
        return;
    }

    public void set_EpisodeNoLabel(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsWorldBloomCell(bool value)
    {
        return;
    }

    public void set_ScreenBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_StoryBannerName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_StoryTitle(string value)
    {
        TailCall(Unresolved);
    }

}
