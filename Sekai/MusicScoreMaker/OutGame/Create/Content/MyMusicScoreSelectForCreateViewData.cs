// Sekai.MusicScoreMaker.OutGame.Create.Content.MyMusicScoreSelectForCreateViewData
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class MyMusicScoreSelectForCreateViewData
{
    public MyMusicScoreSelectForCreateViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.PublishedMusicScoreList.PublishedMusicScoreListViewData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewDataBase..ctor);
    }

}
