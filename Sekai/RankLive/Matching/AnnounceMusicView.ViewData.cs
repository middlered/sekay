// Sekai.RankLive.Matching.AnnounceMusicView.ViewData
namespace Sekai.RankLive.Matching;

class AnnounceMusicView.ViewData
{
    public ViewData(int musicDifficultyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicDifficulty(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetJacketResourceInfo(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x21 == 0) goto B10;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B12;
        _ = MasterMusicModel.Title;
        goto B11;

    B10:

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

}
