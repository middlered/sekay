// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetailViewData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchDetailViewData
{
    public SearchDetailViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicScoreTagFilterViewData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase..ctor);
    }

    public List<string> get_DifficultyPlayLevelKeys()
    {
        return Result();
    }

    public int get_FullComboRateRangeIndex()
    {
        return Result();
    }

    public List<string> get_FullComboRateRangeKeys()
    {
        return Result();
    }

    public int get_MaxDifficultyPlayLevelIndex()
    {
        return Result();
    }

    public int get_MinDifficultyPlayLevelIndex()
    {
        return Result();
    }

    public void set_DifficultyPlayLevelKeys(List<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_FullComboRateRangeIndex(int value)
    {
        return;
    }

    public void set_FullComboRateRangeKeys(List<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_MaxDifficultyPlayLevelIndex(int value)
    {
        return;
    }

    public void set_MinDifficultyPlayLevelIndex(int value)
    {
        return;
    }

}
