// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterViewData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicScoreTagFilterViewData
{
    public MusicScoreTagFilterViewData()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public void ApplyFilteredTagName(string tagName)
    {
        TailCall(Unresolved);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public string get_FilteredTagName()
    {
        return Result();
    }

    public bool get_IsFiltered()
    {
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        return Result();
    }

    private void set_FilteredTagName(string value)
    {
        TailCall(Unresolved);
    }

}
