// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.MusicScoreFilterTabList
namespace Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab;

class MusicScoreFilterTabList
{
    public MusicScoreFilterTabList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.GenericTabList<object, object>..ctor);
    }

}
