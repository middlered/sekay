// Sekai.ScreenLayerCheerfulLiveCellPhone
namespace Sekai;

class ScreenLayerCheerfulLiveCellPhone
{
    public ScreenLayerCheerfulLiveCellPhone()
    {
        TailCall(Sekai.ScreenLayerLiveCellPhoneBase..ctor);
    }

    protected override void MoveToTargetPosition(int positionIndex)
    {
        if (x8 == 0) goto B19;
        // cmp w9, w1
        if (ArmCondition.LS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B19;
        // cmp w9, w20
        if (ArmCondition.LS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localScale;
        if (x8 == 0) goto B19;
        // cmp w9, w20
        if (ArmCondition.LS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localPosition;
        if (x8 == 0) goto B19;
        // cmp w20, w9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localScale;
        if (x8 == 0) goto B19;
        // cmp w20, w9
        if (ArmCondition.HS) goto B20;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions.DORotate);

    B19:
        UnresolvedCall();

    B20:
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
        if (x0 == 0) goto B6;
        TailCall(Sekai.CollaborationModeToggle.Dispose);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    public void SetupDifficultySelect(int musicId, int vocalId, MusicDifficulty difficulty, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UIPartsGroupMusicDifficultyClearStatus.Show(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        ScreenLayerCheerfulLiveCellPhone.SetupMusicContent(/* … */);
        if (x0 == 0) goto B17;
        JacketContent.MoveToJacketPosition(/* … */);
        if (x0 == 0) goto B17;
        CollaborationModeToggle.Setup(/* … */);
        if (x0 == 0) goto B17;
        CollaborationModeToggle.SwitchIsTouchable(/* … */);
        TailJumpIndirect(x3);

    B17:
        UnresolvedCall();
    }

    public void SetupLoadingContent(List<PlayerInfo> playerPartyInfo, List<PlayerInfo> rivalPartyInfo, int eventId, int playerTeamId, int rivalTeamId, string playerTeamName, string rivalTeamName)
    {
        ScreenLayerLiveCellPhoneBase.AllContentDeactivate(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        CheerfulLoadingContent.Setup(/* … */);
        if (x0 == 0) goto B7;
        CheerfulLoadingContent.Setup(/* … */);
        TailJumpIndirect(x3);

    B7:
        UnresolvedCall();
    }

    public void SetupMusicContent(MasterMusicAllModel musicAll, int vocalId, MusicDifficulty difficulty, LiveType liveType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        JacketContent.SetupMusicSelect(/* … */);
        if (x0 == 0) goto B12;
        UIPartsGroupMusicDifficultyClearStatus.Setup(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        MusicInfoContent.Setup(/* … */);
        _ = MasterMusicAllModel.Id;
        if (x22 == 0) goto B12;
        DifficultySelectContent.Setup(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.GetValidMusicVocalCount(/* … */);
        // cmp w0, #1
        UnresolvedCall();
        CallConstructor<CommonButtonContent.EnableButtonInfo>(/* … */);
        if (x0 == 0) goto B12;
        CommonButtonContent.Setup(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.MultiFinalConfirmButtonContent.Setup);

    B12:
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

    public void UpdatePlayerTeamLoadingProgress(int index, int progress)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CheerfulLoadingContent.UpdateProgress);

    B5:
        UnresolvedCall();
    }

    public void UpdateRivalTeamLoadingProgress(int index, int progress)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CheerfulLoadingContent.UpdateProgress);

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

    public void set_OnClickDifficulty(Action<MusicDifficulty> value)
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
