// Sekai.ScreenLayerFreeLiveCellPhone
namespace Sekai;

class ScreenLayerFreeLiveCellPhone
{
    public ScreenLayerFreeLiveCellPhone()
    {
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase..ctor);
    }

    public void ConfirmDifficulty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DifficultySelectContent.ConfirmDifficulty);

    B5:
        UnresolvedCall();
    }

    private void ContentsFadeIn()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);

    B4:
        UnresolvedCall();
    }

    public void HideShuffleView()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.JacketContent.HideShuffleView);

    B5:
        UnresolvedCall();
    }

    public void HideTournamentHighScore()
    {
        if (x0 == 0) goto B3;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.CellPhoneTournamentContentView.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenBootDone(/* … */);
        if (x19 == 0) goto B8;
        // cmp w10, w8
        if (ArmCondition.LO) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B10;
        // cmp x8, x1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B11;
        TailCall(Sekai.SoloLiveTransitionEffectContent.Setup);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        SoloLiveTransitionEffectContent.Dispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.CollaborationModeToggle.Dispose);

    B2:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B20;
        UnityEngine.Transform.set_position(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B20;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B20;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B20;
        _ = UnityEngine.Transform.localScale;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localPosition(/* … */);
        ScreenLayerFreeLiveCellPhone.ContentsFadeIn(/* … */);

    B21:
        CallIndirect(x9);
        MusicCollaborationUtility.DownloadCollaborationToggleAssetBundleAsync(/* … */);
        UnresolvedCall();
        return;

    B20:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void PlayButtonEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.PlayButtonEffect);

    B5:
        UnresolvedCall();
    }

    public void PlayTapEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        SoloLiveTransitionEffectContent.PlayTapEffect(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySE);

    B7:
        UnresolvedCall();
    }

    public UniTask PlayTransitionEffect(CancellationToken ct)
    {
        // Async MoveNext: 1016 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.SoloLiveTransitionEffectContent.PlayStartEffect x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RefreshCustomMusicScoreAuthorName(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B7:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.GetFormat(/* … */);
        if (x19 == 0) goto B13;
        TailJumpIndirect(x3);

    B12:
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RefreshDifficultyView(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DifficultySelectContent.Refresh);

    B5:
        UnresolvedCall();
    }

    public void SelectDifficulty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DifficultySelectContent.SelectDifficulty);

    B5:
        UnresolvedCall();
    }

    public void SetMusicData(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B19;
        JacketContent.SetMusicData(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MusicInfoContent.SetMusicData(/* … */);
        if (x0 == 0) goto B19;
        _ = MasterMusicAllModel.Id;
        if (x21 == 0) goto B19;
        DifficultySelectContent.Setup(/* … */);
        ScreenLayerFreeLiveCellPhone.SetupCommonButtonContent(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        MainButtonContent.SetMusicData(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B19;
        ScoreRankContent.SetMusicData(/* … */);
        if (x24 == 0) goto B13;
        if (x0 == 0) goto B19;
        ScoreRankContent.SetupEmpty(/* … */);

    B13:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        PreliminaryTournamentUtility.GetCurrentPreliminaryTournamentResult(/* … */);
        UnresolvedCall();
        CallConstructor<UserPreliminaryTournamentLiveResultModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        CellPhoneTournamentContentView.SetHighScore(/* … */);
        if (x0 == 0) goto B19;
        _ = UserPreliminaryTournamentLiveResultModel.ExistsScore;
        if (x19 == 0) goto B19;
        TailCall(Sekai.CellPhoneTournamentContentView.SetActiveGrayOutCover);

    B19:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, ScreenLayerFreeLiveCellPhone.DisplayMode mode, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        ScoreRankContent.Initialize(/* … */);
        if (x20 == 0) goto B36;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        PreliminaryTournamentUtility.GetCurrentPreliminaryTournamentResult(/* … */);
        goto B16;

    B15:

    B16:
        UnresolvedCall();
        CallConstructor<UserPreliminaryTournamentLiveResultModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B36;
        CellPhoneTournamentContentView.Initialize(/* … */);
        if (x0 == 0) goto B36;
        CollaborationModeToggle.Hide(/* … */);
        // cmp w22, #1
        if (ArmCondition.LE) goto B43;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B29;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B30;
        // cmp w22, #4
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupChallengeLiveClosed);

    B43:
        if (w22 == 0) goto B19;
        // cmp w22, #1
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupMyListMusicSelect);

    B29:
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupSoloLiveFinalConfirm);

    B30:
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupTournamentLiveFinalConfirm);

    B19:
        TailCall(Sekai.ScreenLayerFreeLiveCellPhone.SetupMusicSelect);

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B22:
        if (w8 == 0) goto B34;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B36:
        UnresolvedCall();
    }

    private void SetupChallengeLiveClosed(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B13;
        JacketContent.SetupMusicSelect(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MusicInfoContent.Setup(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B13;
        ScoreRankContent.SetMusicData(/* … */);
        if (x23 == 0) goto B23;
        if (x0 == 0) goto B13;
        ScoreRankContent.SetupEmpty(/* … */);

    B23:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        SoloLiveFinalConfirmContent.Setup(/* … */);
        ScreenLayerFreeLiveCellPhone.SetupCommonButtonContent(/* … */);
        if (x0 == 0) goto B13;
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        if (x0 == 0) goto B13;
        UIPartsMusicDifficultyLabel.Show(/* … */);
        if (x0 == 0) goto B13;
        CollaborationModeToggle.Setup(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private void SetupCommonButtonContent(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, bool enableSetting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        ScreenLayerFreeLiveCellPhone.MusicSelectData.EnabledChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.CommonButtonContent.Setup);

    B5:
        UnresolvedCall();
    }

    public void SetupEmpty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B13;
        JacketContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B13;
        MusicInfoContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B13;
        DifficultySelectContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B13;
        CommonButtonContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B13;
        MainButtonContent.ChangeEnableDecideButton(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B13;
        CellPhoneTournamentContentView.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        ScoreRankContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B13;
        UIPartsMusicDifficultyLabel.Hide(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private void SetupFinalConfirm(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B33;
        if (x0 == 0) goto B33;
        JacketContent.SetupMusicSelect(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        MusicInfoContent.Setup(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        SoloLiveFinalConfirmContent.Setup(/* … */);
        ScreenLayerFreeLiveCellPhone.SetupCommonButtonContent(/* … */);
        if (x0 == 0) goto B33;
        // cmp x21, #0
        UIPartsMusicDifficultyLabel.Setup(/* … */);
        if (x0 == 0) goto B33;
        UIPartsMusicDifficultyLabel.Show(/* … */);
        if (x0 == 0) goto B33;
        // cmp x21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        _ = ApiData.UserCustomMusicScorePublishedResponse.ResolvedUserName;
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        if (x21 == 0) goto B33;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B28:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B33;
        TailJumpIndirect(x3);

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupMusicSelect(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B23;
        if (x1 == 0) goto B16;
        if (x0 == 0) goto B23;
        JacketContent.SetupMusicSelect(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MusicInfoContent.Setup(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B23;
        ScoreRankContent.SetMusicData(/* … */);
        if (x24 == 0) goto B30;
        if (x0 == 0) goto B23;
        ScoreRankContent.SetupEmpty(/* … */);

    B30:
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.Id;
        if (x21 == 0) goto B23;
        DifficultySelectContent.Setup(/* … */);
        if (x0 != 0) goto B17;
        goto B23;

    B16:
        ScreenLayerFreeLiveCellPhone.SetupEmpty(/* … */);
        if (x0 == 0) goto B23;

    B17:
        CellPhoneTournamentContentView.SetHighScore(/* … */);
        if (x0 == 0) goto B23;
        _ = UserPreliminaryTournamentLiveResultModel.ExistsScore;
        if (x21 == 0) goto B23;
        CellPhoneTournamentContentView.SetActiveGrayOutCover(/* … */);
        if (x8 == 0) goto B20;
        if (x0 != 0) goto B33;
        goto B23;

    B20:
        if (x0 == 0) goto B23;

    B33:
        MainButtonContent.Setup(/* … */);
        ScreenLayerFreeLiveCellPhone.SetupCommonButtonContent(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        UnresolvedCall();
    }

    private void SetupMyListMusicSelect(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        ScreenLayerFreeLiveCellPhone.SetupMusicSelect(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void SetupScoreRankContent(MasterMusicAll musicAll, MusicDifficulty difficulty, bool shouldShowHighScoreBadge, bool isCustomScoreSelected = false)
    {
        if (x0 == 0) goto B3;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B3;
        ScoreRankContent.SetMusicData(/* … */);
        if (w19 == 0) goto B9;
        if (x0 == 0) goto B3;
        TailCall(Sekai.ScoreRankContent.SetupEmpty);

    B9:
        return;

    B3:
        UnresolvedCall();
    }

    private void SetupSoloLiveFinalConfirm(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        ScreenLayerFreeLiveCellPhone.SetupFinalConfirm(/* … */);
        if (x19 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        ScoreRankContent.Show(/* … */);
        if (x0 == 0) goto B5;
        ScoreRankContent.SetMusicData(/* … */);
        if (x23 == 0) goto B14;
        if (x0 == 0) goto B5;
        ScoreRankContent.SetupEmpty(/* … */);

    B14:
        if (x0 == 0) goto B5;
        TailCall(Sekai.CollaborationModeToggle.Setup);

    B5:
        UnresolvedCall();
    }

    private void SetupTournamentLiveFinalConfirm(ScreenLayerFreeLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        ScreenLayerFreeLiveCellPhone.SetupFinalConfirm(/* … */);
        if (x0 == 0) goto B5;
        CellPhoneTournamentContentView.SetHighScore(/* … */);
        if (x0 == 0) goto B5;
        _ = UserPreliminaryTournamentLiveResultModel.ExistsScore;
        if (x20 == 0) goto B5;
        CellPhoneTournamentContentView.SetActiveGrayOutCover(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.CellPhoneTournamentContentView.SetActive);

    B5:
        UnresolvedCall();
    }

    public void ShowShuffleView(MusicDifficulty difficulty)
    {
        ScreenLayerFreeLiveCellPhone.SetupEmpty(/* … */);
        if (x0 == 0) goto B3;
        JacketContent.ShowShuffleView(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.DifficultySelectContent.SetupShuffleView);

    B3:
        UnresolvedCall();
    }

    public void ShowTournamentHighScore()
    {
        if (x0 == 0) goto B3;
        ScoreRankContent.Hide(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.CellPhoneTournamentContentView.SetActive);

    B3:
        UnresolvedCall();
    }

    public void StopAllEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.StopAllEffect);

    B5:
        UnresolvedCall();
    }

    public void SuppressAwakeStopEffect()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void onClickTournamentHighScoreButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.TournamentMusicScoreDetailSubWindowDialog.Initialize);

    B8:
        UnresolvedCall();
    }

    public void set_OnClickChangeMusicScore(Action<MusicDifficulty> value)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void set_OnClickChangeVocal(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickDecide(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickDifficulty(Action<MusicDifficulty> value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickRandom(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickRank(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickSetting(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickStart(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

}
