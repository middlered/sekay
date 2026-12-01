// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateModel
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerDifficultySelectForCreateModel
{
    public ScreenLayerMusicScoreMakerDifficultySelectForCreateModel(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateViewData>(/* … */);
        TailCall(Unresolved);
    }

    public void ApplyMusic()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x21 != 0) goto B12;
        goto B23;

    B9:
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateModel.SetupEmpty);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x21 == 0) goto B23;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B23;
        _ = MasterMusicModel.Title;
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterMusicAll.ArtistName;
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        TailCall(Unresolved);

    B23:
        UnresolvedCall();
    }

    private void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (x19 == 0) goto B15;

    B10:
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (x19 != 0) goto B10;

    B15:
        UnresolvedCall();
    }

    private void SetupMusicJacketResourceInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x19 == 0) goto B6;

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public ScreenLayerMusicScoreMakerDifficultySelectForCreateViewData get_ViewData()
    {
        return Result();
    }

    private void set_MusicId(int value)
    {
        return;
    }

    private void set_ViewData(ScreenLayerMusicScoreMakerDifficultySelectForCreateViewData value)
    {
        TailCall(Unresolved);
    }

}
