// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.MusicScoreFilterTabData
namespace Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab;

class MusicScoreFilterTabData
{
    public MusicScoreFilterTabData(int index, MusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<UI.GenericTabData>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MusicScoreFilterTabData(int index, string defaultText)
    {
        CallConstructor<UI.GenericTabData>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
