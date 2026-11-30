// Sekai.SideStoryEpisodeSelectListView.ViewData
namespace Sekai;

class SideStoryEpisodeSelectListView.ViewData
{
    public ViewData(MasterGameCharacter gameCharacter, Action onClickFilterButton, Action onFinishedSideStory, Action onPlayStory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B4;
        StoryViewUtility.GetSideStoryCardList(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Story.SideStory.SideStoryFilteredData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Story.SideStory.SortData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SetFilteredData(SideStoryFilteredData filteredData)
    {
        TailCall(Unresolved);
    }

    public IReadOnlyList<MasterCard> get_DataListAll()
    {
        return Result();
    }

    public SideStoryFilteredData get_FilteredData()
    {
        return Result();
    }

    public MasterGameCharacter get_GameCharacter()
    {
        return Result();
    }

    public Action get_OnClickFilterButton()
    {
        return Result();
    }

    public Action get_OnFinishedSideStory()
    {
        return Result();
    }

    public Action get_OnPlayStory()
    {
        return Result();
    }

    public SortData get_SortData()
    {
        return Result();
    }

    private void set_FilteredData(SideStoryFilteredData value)
    {
        TailCall(Unresolved);
    }

}
