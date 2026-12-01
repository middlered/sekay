// Sekai.ScreenLayerRankLiveCellPhone
namespace Sekai;

class ScreenLayerRankLiveCellPhone
{
    public ScreenLayerRankLiveCellPhone()
    {
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase..ctor);
    }

    public void ChangeEnableDecideButton(bool isEnable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiFinalConfirmButtonContent.ChangeEnableDecideButton);

    B5:
        UnresolvedCall();
    }

    private void MoveToTargetPosition(int positionIndex, Transform targetTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        // cmp w9, w20
        if (ArmCondition.LE) goto B13;
        // cmp w9, w20
        if (ArmCondition.LS) goto B26;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B25;
        // cmp w9, w20
        if (ArmCondition.LS) goto B26;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.localScale;
        if (x8 == 0) goto B25;
        // cmp w9, w20
        if (ArmCondition.LS) goto B26;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions.DORotate);

    B13:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CollaborationModeToggle.Dispose);

    B5:
        UnresolvedCall();
    }

    public void ResetToInitPosition(bool deactivateAllContent)
    {
        ScreenLayerLiveCellPhoneBase.WarpToTargetPosition(/* … */);
        ScreenLayerLiveCellPhoneBase.WarpToTargetPosition(/* … */);
        if (w20 == 0) goto B2;
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase.AllContentDeactivate);

    B2:
        return;
    }

    public void SetUpFinalConfirm(MasterMusicAllModel musicAll, MasterMusicVocal masterMusicVocal, MasterMusicDifficulty masterMusicDifficulty, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UIPartsGroupMusicDifficultyClearStatus.Show(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        JacketContent.SetupMusicSelect(/* … */);
        if (x0 == 0) goto B25;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        if (x19 == 0) goto B25;
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B25;
        MusicInfoContent.Setup(/* … */);
        if (x21 == 0) goto B25;
        _ = MasterMusicDifficulty.MusicDifficulty;
        if (x22 == 0) goto B25;
        MultiFinalConfirmButtonContent.Setup(/* … */);
        if (x0 == 0) goto B25;
        DifficultyFinalConfirmContent.SetUp(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        MusicUtility.GetValidMusicVocalCount(/* … */);
        // cmp w0, #1
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B25;
        CommonButtonContent.Setup(/* … */);
        if (x0 == 0) goto B25;
        TailCall(Sekai.CollaborationModeToggle.Setup);

    B25:
        UnresolvedCall();
    }

    public void SetUpLording(RankLivePlayerInfoPayload myInfo, RankLivePlayerInfoPayload rivalInfo, string myName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterCard(/* … */);
        // tst w8, #1
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x24 == 0) goto B15;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B15;
        UI.UITextureLoader.Load(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterCard(/* … */);
        // tst w8, #1
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetCharacterThumbnailName(/* … */);
        if (x24 == 0) goto B15;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B15;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B15;
        RankLiveLoadingContent.SetUp(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.RankLiveLoadingContent.SetUp);

    B15:
        UnresolvedCall();
    }

    public void ShowCellPhone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B16;
        if (x9 == 0) goto B20;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B20:
        UnresolvedCall();
        goto B21;

    B14:

    B21:
        TailJumpIndirect(x3);

    B16:
        UnresolvedCall();
    }

    public void ShowLoading()
    {
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerRankLiveCellPhone.MoveToTargetPosition(/* … */);
        TailCall(Sekai.ScreenLayerRankLiveCellPhone.MoveToTargetPosition);

    B9:
        UnresolvedCall();
    }

    public void SwitchButtonState(MultiFinalConfirmButtonContent.ButtonState state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiFinalConfirmButtonContent.SwitchButtonState);

    B5:
        UnresolvedCall();
    }

    public void SwitchCollaborationToggleContent(bool isTouchable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CollaborationModeToggle.SwitchIsTouchable);

    B5:
        UnresolvedCall();
    }

    public void SwitchConfirmButtonState(PlayerStep playerStep)
    {
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #3
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.MultiFinalConfirmButtonContent.SwitchButtonState);

    B4:
        if (x0 == 0) goto B7;
        TailCall(Sekai.MultiFinalConfirmButtonContent.SwitchButtonState);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void UpdateMusicJacket(MasterMusicAllModel musicAll, int vocalId)
    {
        if (x0 == 0) goto B4;
        JacketContent.SetMusicData(/* … */);
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicInfoContent.SetMusicData);

    B4:
        UnresolvedCall();
    }

    public void UpdatePlayerProgress(float progress)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLiveLoadingContent.UpdateProgress);

    B5:
        UnresolvedCall();
    }

    public void UpdateRivalProgress(float progress)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLiveLoadingContent.UpdateProgress);

    B5:
        UnresolvedCall();
    }

    public float get_PlayerProgress()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLiveLoadingContent.get_Progress);

    B5:
        UnresolvedCall();
    }

    public float get_RivalProgress()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.RankLiveLoadingContent.get_Progress);

    B5:
        UnresolvedCall();
    }

    public void set_OnChangeVocalButton(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickCancel(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnClickReady(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void set_OnSettingButton(Action value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

}
