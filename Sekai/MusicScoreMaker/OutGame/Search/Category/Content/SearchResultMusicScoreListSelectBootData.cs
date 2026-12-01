// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchResultMusicScoreListSelectBootData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class SearchResultMusicScoreListSelectBootData
{
    public SearchResultMusicScoreListSelectBootData(int musicId = -1, int musicScoreTagId = -1, MusicDifficulty difficulty = (MusicDifficulty)0, SearchDetailDefines.SortCategoryType sortCategory = (SearchDetailDefines.SortCategoryType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

}
