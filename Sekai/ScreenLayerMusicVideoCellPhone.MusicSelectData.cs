// Sekai.ScreenLayerMusicVideoCellPhone.MusicSelectData
namespace Sekai;

class ScreenLayerMusicVideoCellPhone.MusicSelectData
{
    public MusicSelectData(int musicId, int vocalId, MusicDifficulty difficulty, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B7;

    B5:
        UnresolvedCall();
        return Result();

    B6:
        if (x21 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    public bool EnabledChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = MasterMusicAllModel.Id;
        if (w9 == 0) goto B14;
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (w0 == 0) goto B15;

    B5:
        if (x0 == 0) goto B9;
        TailCall(Sekai.MasterMusicAllModel.get_ExistsMultipleMusicVocals);

    B14:
        UnresolvedCall();
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (w0 != 0) goto B5;

    B15:
        return Result();

    B9:
        UnresolvedCall();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public LiveType get_LiveType()
    {
        return Result();
    }

    public MasterMusicAllModel get_MusicAllModel()
    {
        return Result();
    }

    public int get_VocalId()
    {
        return Result();
    }

}
