// Sekai.ScreenLayerMultiLiveCellPhone
namespace Sekai;

class ScreenLayerMultiLiveCellPhone
{
    public ScreenLayerMultiLiveCellPhone()
    {
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase..ctor);
    }

    private void AllContentDeactivate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        UnityEngine.Transform.GetEnumerator(/* … */);

    B4:
        if (x19 == 0) goto B35;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x19 == 0) goto B36;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        // cmp w10, w9
        if (ArmCondition.LO) goto B34;
        // cmp x8, x1
        if (ArmCondition.NE) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B52:
        if (x9 == 0) goto B53;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B53:
        UnresolvedCall();
        goto B54;

    B30:

    B54:
        CallIndirect(x9);

    B32:
        if (x19 != 0) goto B41;
        return;

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B52;
        goto B32;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DecideMusicShuffle(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.JacketContent.DecideMultiLiveMusicShuffle);

    B5:
        UnresolvedCall();
    }

    public void InitializeJacketLiveType(LiveType liveType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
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
        TailCall(Sekai.MusicCollaborationUtility.DownloadCollaborationToggleAssetBundleAsync);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public UniTask PlayTransitionEffect(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 69 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.SoloLiveTransitionEffectContent.PlayStartEffect x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1108 bytes total.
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

    public void SelectDifficulty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.DifficultySelectContent.SelectDifficulty);

    B5:
        UnresolvedCall();
    }

    public void SetAllowedDifficulties(MusicDifficulty[] allowedDifficulties)
    {
        TailCall(Unresolved);
    }

    public void SetMusicData(ScreenLayerMultiLiveCellPhone.MusicSelectData musicSelectData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B14;
        JacketContent.SetMusicData(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MusicInfoContent.SetMusicData(/* … */);
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.Id;
        if (x21 == 0) goto B14;
        DifficultySelectContent.Setup(/* … */);
        ScreenLayerMultiLiveCellPhone.MusicSelectData.EnabledChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B14;
        CommonButtonContent.Setup(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MultiMusicSelectButtonContent.SetMusicData(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(Sekai.MultiFinalConfirmButtonContent.SetMusicData);

    B14:
        UnresolvedCall();
    }

    public void SetupEmpty(MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B7;
        JacketContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B7;
        MusicInfoContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B7;
        DifficultySelectContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B7;
        CommonButtonContent.SetupEmpty(/* … */);
        if (x0 == 0) goto B7;
        MultiMusicSelectButtonContent.ChangeEnableDecideButton(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MultiFinalConfirmButtonContent.ChangeEnableDecideButton);

    B7:
        UnresolvedCall();
    }

    public void SetupFinalConfirm(int musicId, int vocalId, MusicDifficulty difficulty, bool isDifficultySelectDisabled = false, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomMusicScoreDic, Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> selectableCustomMusicScoreListDic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMultiLiveCellPhone.AllContentDeactivate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        UIPartsGroupMusicDifficultyClearStatus.Show(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x0 == 0) goto B23;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        if ((w25 & (1UL << 0)) == 0) goto B36;
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B32:
        if (w8 == 0) goto B43;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        goto B37;

    B36:

    B37:
        if (x0 == 0) goto B23;
        DifficultySelectContent.Setup(/* … */);
        if (x0 == 0) goto B23;
        MultiFinalConfirmButtonContent.Setup(/* … */);
        if (x0 == 0) goto B23;
        JacketContent.MoveToJacketPosition(/* … */);
        if (x0 == 0) goto B23;
        MusicInfoContent.Setup(/* … */);
        if (x26 == 0) goto B23;
        _ = MasterMusicAllModel.ExistsMultipleMusicVocals;
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B23;
        CommonButtonContent.Setup(/* … */);
        if (x0 == 0) goto B23;
        CollaborationModeToggle.Setup(/* … */);
        if (x0 == 0) goto B23;
        CollaborationModeToggle.SwitchIsTouchable(/* … */);
        TailJumpIndirect(x3);

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B23:
        UnresolvedCall();
    }

    public void SetupLoadingContent(List<PlayerInfo> partyInfo)
    {
        ScreenLayerMultiLiveCellPhone.AllContentDeactivate(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        MultiLoadingContent.Setup(/* … */);
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public void SetupMusicSelect(ScreenLayerMultiLiveCellPhone.MusicSelectData musicSelectData, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        ScreenLayerMultiLiveCellPhone.AllContentDeactivate(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UIPartsGroupMusicDifficultyClearStatus.Hide(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B24;
        if (x1 == 0) goto B21;
        if (x0 == 0) goto B24;
        JacketContent.SetupMusicSelect(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        MusicInfoContent.Setup(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        MultiMusicSelectButtonContent.Setup(/* … */);
        ScreenLayerMultiLiveCellPhone.MusicSelectData.EnabledChangeVocal(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 != 0) goto B23;
        goto B24;

    B21:
        ScreenLayerMultiLiveCellPhone.SetupEmpty(/* … */);
        if (x0 == 0) goto B24;
        MultiMusicSelectButtonContent.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B24;

    B23:
        CommonButtonContent.Setup(/* … */);
        TailJumpIndirect(x3);

    B24:
        UnresolvedCall();
    }

    public void SetupMusicShuffle()
    {
        ScreenLayerMultiLiveCellPhone.AllContentDeactivate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UIPartsGroupMusicDifficultyClearStatus.Hide(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        JacketContent.SetupMultiLiveMusicShuffle(/* … */);
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public void SetupTransitionEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoloLiveTransitionEffectContent.Setup);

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

    public void SwitchFinalConfirmButtonState(MultiFinalConfirmButtonContent.ButtonState state, MusicDifficulty difficulty)
    {
        if (x0 == 0) goto B8;
        MultiFinalConfirmButtonContent.SwitchButtonState(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B5;
        if (w21 != 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.DifficultySelectContent.SelectDifficulty);

    B5:
        if (x0 == 0) goto B8;
        TailCall(Sekai.DifficultySelectContent.ConfirmDifficulty);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdateFinalConfirmButtonContent(int musicId, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiFinalConfirmButtonContent.SetMusicData);

    B5:
        UnresolvedCall();
    }

    public void UpdateJacket(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(Sekai.JacketContent.SetMusicData);

    B5:
        UnresolvedCall();
    }

    public void UpdateLoadingProgress(int index, float progress)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiLoadingContent.UpdateProgress);

    B5:
        UnresolvedCall();
    }

    public void UpdateMusicData(MasterMusicAll musicAll, int vocalId)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicInfoContent.SetMusicData);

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

    public void set_OnClickReady(Action value)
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

}
