// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreatePresenter
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerDifficultySelectForCreatePresenter
{
    public ScreenLayerMusicScoreMakerDifficultySelectForCreatePresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.Dispose);

    B2:
        return;
    }

    private void OnDecide(MusicDifficulty difficulty)
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreatePresenter.<>c__DisplayClass3_0>(/* … */);
        if (x8 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMusicScoreMakerDifficultySelectForCreateView view, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateModel.ApplyMusic(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.Setup(/* … */);
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.Refresh(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.LoadAndPlayBGM);

    B10:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
