// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerDifficultySelectForCreateView
{
    public ScreenLayerMusicScoreMakerDifficultySelectForCreateView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void LoadAndPlayBGM()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x0 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<Sound.MusicShortBGMPlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;

    B7:
        TailCall(Sekai.Sound.MusicShortBGMPlayer.Load);

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        goto B11;

    B19:
        UnresolvedCall();
    }

    private void LoadJacket()
    {
        if (x0 == 0) goto B4;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B4:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if (x0 == 0) goto B8;
        UI.UITextureLoader.Unload(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerDifficultySelectForCreateView.SetupDifficultyButtons);

    B8:
        UnresolvedCall();
    }

    public void SetBGMDisposeCallback(Action<MusicShortBGMPlayer> callback)
    {
        TailCall(Unresolved);
    }

    public void Setup(ScreenLayerMusicScoreMakerDifficultySelectForCreateViewData viewData, Action<MusicDifficulty> onSelectDifficulty)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void SetupDifficultyButtons()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        goto B6;

    B4:
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        if (x8 == 0) goto B28;

    B6:
        // cmp x20, x9
        if (ArmCondition.GE) goto B29;
        if (x9 == 0) goto B28;
        if (x22 == 0) goto B28;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp x20, w0, sxtw
        if (ArmCondition.GE) goto B4;
        goto B16;

    B15:
        CallIndirect(x8);
        // cmp x20, w0, sxtw
        if (ArmCondition.GE) goto B4;

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x23 == 0) goto B28;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        UnresolvedCall();
        if (x21 == 0) goto B28;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B28;
        _ = MasterMusicDifficultyModel.PlayLevel;
        MusicScoreMaker.OutGame.Create.DifficultySelectButton.Setup(/* … */);
        if (x8 != 0) goto B6;

    B28:
        UnresolvedCall();

    B29:
        return;
    }

    private void Unload()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

}
