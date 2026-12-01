// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoModel
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content;

class MusicScoreInfoModel
{
    public MusicScoreInfoModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);
    }

}
