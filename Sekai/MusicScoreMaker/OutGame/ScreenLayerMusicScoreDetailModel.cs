// Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailModel
namespace Sekai.MusicScoreMaker.OutGame;

class ScreenLayerMusicScoreDetailModel
{
    public ScreenLayerMusicScoreDetailModel(MusicScoreData musicScoreData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScoreDetailViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void AddPreviewCurrentMusicTime(float time)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.AddCurrentMusicTime);

    B3:
        UnresolvedCall();
    }

    private void ApplyDetailInfoViewData(MusicDifficulty musicDifficulty)
    {
        // Generated implementations: 3, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCustomMusicScoreTags(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x22 != 0) goto B12;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B8:
        if (w8 == 0) goto B24;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B26;
        MusicScoreMaker.OutGame.MusicScoreData.GetDisplayAuthorName(/* … */);
        if (x0 == 0) goto B26;
        _ = MusicScoreMaker.OutGame.MusicScoreData.HasBaseMusicScore;
        if (x8 == 0) goto B26;
        if (x25 == 0) goto B26;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.Apply(/* … */);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B26:
        UnresolvedCall();
    }

    private void ApplyPreviewInfoViewData(MasterMusicAll masterMusicAll, MusicDifficulty musicDifficulty)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.Apply(/* … */);
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void ApplyViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x8 == 0) goto B10;
        MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailModel.ApplyDetailInfoViewData(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.Apply(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void DisableReadyPreviewPlaying()
    {
        return;
    }

    public void EnableReadyPreviewPlaying()
    {
        return;
    }

    public void Setup()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.ScreenLayerMusicScoreDetailModel.ApplyViewData);
    }

    public bool get_IsPlayingPreview()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool get_IsReadyPreviewPlaying()
    {
        return Result();
    }

    private bool get_ShouldPlayingPreview()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MusicScoreDetailViewData get_ViewData()
    {
        return Result();
    }

    private void set_IsReadyPreviewPlaying(bool value)
    {
        return;
    }

}
