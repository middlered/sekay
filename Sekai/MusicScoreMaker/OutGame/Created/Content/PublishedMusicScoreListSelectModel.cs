// Sekai.MusicScoreMaker.OutGame.Created.Content.PublishedMusicScoreListSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class PublishedMusicScoreListSelectModel
{
    public PublishedMusicScoreListSelectModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>>(/* … */);
        if (x8 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void ApplyContentType(Defines.ContentType contentType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyContentType);

    B2:
        UnresolvedCall();
    }

    public void ApplyFilter(MusicScoreFilterData filterData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplyFilter);

    B2:
        UnresolvedCall();
    }

    public void ApplySelectedMusicScore(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySelectedMusicScore);

    B2:
        UnresolvedCall();
    }

    public void ApplySortOrder(SortOrderBy sortOrder)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.ApplySortOrder);

    B2:
        UnresolvedCall();
    }

    public MusicScoreData GetSelectedMusicScoreData()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.GetSelectedMusicScoreData);

    B2:
        UnresolvedCall();
    }

    public void RebuildMusicScoreListData()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.RebuildMusicScoreListData);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListModel.Setup);

    B2:
        UnresolvedCall();
    }

    public MusicScoreFilterData get_MusicScoreFilterData()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
