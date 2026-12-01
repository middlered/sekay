// Sekai.MusicScoreMaker.OutGame.Created.Content.PublishedMusicScoreListSelectViewData
namespace Sekai.MusicScoreMaker.OutGame.Created.Content;

class PublishedMusicScoreListSelectViewData
{
    public PublishedMusicScoreListSelectViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListViewData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase..ctor);
    }

    public bool get_IsDeleteButtonEnabled()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

}
