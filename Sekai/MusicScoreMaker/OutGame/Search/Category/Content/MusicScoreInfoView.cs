// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoView
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreInfoView
{
    public MusicScoreInfoView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>..ctor);
    }

}
