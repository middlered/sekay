// Sekai.MusicScoreMaker.OutGame.Create.Content.MusicScoreCreateTypeSelectModel
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class MusicScoreCreateTypeSelectModel
{
    public MusicScoreCreateTypeSelectModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentModelBase<object>..ctor);
    }

}
