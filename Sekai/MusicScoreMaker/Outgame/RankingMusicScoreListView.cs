// Sekai.MusicScoreMaker.Outgame.RankingMusicScoreListView
namespace Sekai.MusicScoreMaker.Outgame;

class RankingMusicScoreListView
{
    public RankingMusicScoreListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>..ctor);
    }

    public void Refresh(RankingMusicScoreListCellData[] cellDataArray, int selectedIndex = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.MusicScoreMaker.Outgame.MusicScoreListView<object, object, object, object>.UpdateListData);

    B4:
        UnresolvedCall();
    }

}
