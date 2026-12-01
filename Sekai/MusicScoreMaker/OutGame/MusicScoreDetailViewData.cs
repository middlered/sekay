// Sekai.MusicScoreMaker.OutGame.MusicScoreDetailViewData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreDetailViewData
{
    public MusicScoreDetailViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.ApplyEmpty(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
