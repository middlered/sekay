// Sekai.MusicScoreMaker.OutGame.MusicScoreDetailViewData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreDetailViewData
{
    public MusicScoreDetailViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.ApplyEmpty(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ApplyEmpty(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
