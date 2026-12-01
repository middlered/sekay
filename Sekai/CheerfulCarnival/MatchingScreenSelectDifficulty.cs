// Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty
namespace Sekai.CheerfulCarnival;

class MatchingScreenSelectDifficulty
{
    public MatchingScreenSelectDifficulty()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CloseChangeVocalDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void CloseDialogAll()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B4:
        if (w8 == 0) goto B13;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void CloseOptionDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Destroy()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty.CloseDialogAll);
    }

    public void ErrorExit()
    {
        TailCall(Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty.CloseDialogAll);
    }

    protected override void ExitProcess()
    {
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        CheerfulCarnival.MatchingScreenSelectDifficulty.CloseDialogAll(/* … */);
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B5:
        UnresolvedCall();
    }

    public void In()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B26;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B6:
        if (x0 == 0) goto B42;
        _ = CheerfulCarnival.MultiplayControllerBase<object>.InRoom;
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();
        CheerfulCarnival.MatchingScreenSelectDifficulty.SetupView(/* … */);
        if (x0 == 0) goto B14;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B20;

    B19:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp w27, w8
        if (ArmCondition.GE) goto B27;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        if (x22 == 0) goto B42;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B26:
        return;

    B27:
        if (x26 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        goto B31;

    B30:
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp w27, w8
        if (ArmCondition.GE) goto B37;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B42;
        if (x22 == 0) goto B42;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        goto B30;

    B37:
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (x0 == 0) goto B42;
        CheerfulCarnival.MatchingRoomPartyView.ContentSizeTo(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Multiplay.MultiLiveUtility.StartCountDown(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B42;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x19 == 0) goto B42;
        UnresolvedCall();
        CheerfulCarnival.MatchingRoomPartyView.UpdateStampPosition(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B42:
        UnresolvedCall();
    }

    public override void InitComponent(MatchingController controller, MatchingRoomPartyView partyView, RectTransform animationRoot, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<LastSelectedMusicConfig>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.MultiLiveDataService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.HonorMissionDataService>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.GetLayerComponent<object>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void OnChangeOriginalMv(bool isOn)
    {
        return;
    }

    private void OnChangeVocal()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B64:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        MusicSettingDataList.LoadFromStorage(/* … */);
        if (x0 == 0) goto B76;
        _ = MasterMusicAllModel.Id;
        if (x22 == 0) goto B77;
        MusicSettingDataList.GetOrCreateSettingData(/* … */);
        if (x21 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = ChangeVocalSubWindowDialog.SelectVocalId;
        if (x23 == 0) goto B22;
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.Id;
        if (x23 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        MusicSettingDataList.SaveToStorage(/* … */);
        if (x8 == 0) goto B25;
        Multiplay.MultiLiveUtility.GetLiveTypeEnum(/* … */);
        if (x22 == 0) goto B26;
        ScreenLayerCheerfulLiveCellPhone.SetupMusicContent(/* … */);
        if (x0 == 0) goto B27;
        _ = MasterMusicAllModel.MusicVocals;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B71;
        _ = MasterMusicVocalModel.AssetBundleName;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        AssetBundleNames.GetMusicShortName(/* … */);
        AssetBundleNames.GetMusicShortFileName(/* … */);
        if (x22 == 0) goto B32;
        OutGameBGMController.LoadAndPlayAsync(/* … */);

    B71:
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        if (x0 == 0) goto B30;
        LiveModeButton.SetupLiveMode(/* … */);

    B75:
        return;

    B76:
        UnresolvedCall();
        goto B60;

    B77:
        UnresolvedCall();
        goto B60;

    B78:
        UnresolvedCall();
        goto B60;

    B21:
        UnresolvedCall();
        goto B60;

    B22:
        UnresolvedCall();
        goto B60;

    B23:
        UnresolvedCall();
        goto B60;

    B24:
        UnresolvedCall();
        goto B60;

    B25:
        UnresolvedCall();
        goto B60;

    B26:
        UnresolvedCall();
        goto B60;

    B27:
        UnresolvedCall();
        goto B60;

    B28:
        UnresolvedCall();
        goto B60;

    B29:
        UnresolvedCall();
        goto B60;

    B30:
        UnresolvedCall();
        goto B60;

    B31:
        UnresolvedCall();
        goto B60;

    B32:
        UnresolvedCall();
        goto B60;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        CP.LogUtility.LogException(/* … */);
        goto B75;

    B59:
        UnresolvedCall();
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickChangeVocal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetCurrentVocalId(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.ChangeVocalSubWindowDialog.Setup);

    B10:
        UnresolvedCall();
    }

    private void OnClickLiveSettingsButton()
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.OptionDialog.Setup);

    B7:
        UnresolvedCall();
    }

    private void OnClickPrepare()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B17;
        if (x20 == 0) goto B17;
        _ = CP.Realtime.Room.MyPlayer;
        CheerfulCarnival.MatchingRoom.IsReadyFinal(/* … */);
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CheerfulCarnival.MatchingRoom.CancelReadyFinal(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty.UpdatePrepareDisplay);

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        MusicUtility.GetDifficultyString(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CheerfulCarnival.MatchingRoom.ReadyFinal(/* … */);
        TailCall(Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty.UpdatePrepareDisplay);

    B17:
        UnresolvedCall();
    }

    private void OnFinalCountDownEnd()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B15;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicUtility.GetDifficultyString(/* … */);
        if (x20 == 0) goto B15;
        CheerfulCarnival.MatchingRoom.ReadyFinal(/* … */);
        CheerfulCarnival.MatchingScreenSelectDifficulty.UpdatePrepareDisplay(/* … */);
        if (x8 == 0) goto B15;
        _ = ClientConfig.MultiLive.AutoDisconnectTime;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Sekai.MultiLive.MultiLiveRoomBase.StartDisconnectCountDownTimer);

    B15:
        UnresolvedCall();
    }

    private void OnPlayerReadyFinal(string userId, int teamId, bool isReadyFinal, string difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, w22
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.CheerfulCarnival.MatchingRoomPartyView.SetupDifficulty);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnReadyFinalAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        if (x0 == 0) goto B8;
        ScreenLayerCheerfulLiveCellPhone.SwitchCollaborationToggleContent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B1:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnSelectDifficulty(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B1:
        return;
    }

    public void Out()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MultiLive.MultiLiveRoomBase.StopCountDownTimer(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer(/* … */);
        if (x0 == 0) goto B12;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B17;

    B21:
        if (x25 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        // cmp x26, x8
        if (ArmCondition.LT) goto B24;

    B28:
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MultiLive.MultiLiveRoomBase.GetMasterMultiLiveLobby(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B40;
        if (x0 == 0) goto B40;
        if (x21 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B37:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x20 == 0) goto B40;
        TailCall(Sekai.ScreenLayerHeader.SetScreenSubName);

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Reset()
    {
        return;
    }

    public void SetupBootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        LiveModeButton.SaveChanges(/* … */);
        if (x8 == 0) goto B28;
        if (x20 == 0) goto B28;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x20 == 0) goto B28;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueVsTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        UnresolvedCall();
        CallConstructor<Multiplay.MultiLivePartyInfo>(/* … */);
        UnresolvedCall();
        CallConstructor<Multiplay.MultiLivePartyInfo>(/* … */);
        if (x0 == 0) goto B28;
        _ = MasterMusicAllModel.Id;
        Multiplay.MultiLiveUtility.CreateFormationDatas(/* … */);
        if (x8 == 0) goto B28;
        if (x20 == 0) goto B28;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        if (x8 == 0) goto B28;
        if (x20 == 0) goto B28;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueVsTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVerususRoomPartyMeta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B28;
        _ = MasterMusicModel.Id;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B28;
        System.String.ToLower(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        MusicUtility.GetCurrentVocalId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        Multiplay.MultiLiveUtility.GetLiveType(/* … */);
        MusicCollaborationUtility.GetMusicCollaborationModeState(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<CheerfulCarnivalLiveBootData>(/* … */);
        if (x24 == 0) goto B28;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        LiveBootDataBase.SetLiveMode(/* … */);
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        CallIndirect(x9);
        return;

    B28:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B116;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B116:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B143;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B143;
        ScreenLayerHeader.SetScreenSubName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B143;
        if (x0 == 0) goto B143;
        CheerfulCarnival.CarnivalRoomBase.GetMusicId(/* … */);
        if (x20 == 0) goto B143;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        Multiplay.MultiLiveUtility.GetLiveTypeEnum(/* … */);
        if (x21 == 0) goto B143;
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        if (x8 == 0) goto B143;
        if (x8 == 0) goto B143;
        if (x21 == 0) goto B143;
        if (x0 == 0) goto B143;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        if (x0 != 0) goto B17;
        if (x0 == 0) goto B143;
        MasterMusicAllModel.GetDefaultDifficulty(/* … */);

    B17:
        if (x0 == 0) goto B143;
        CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.AddScreenCellPhone(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B143;
        _ = MasterMusicAllModel.Id;
        if (w8 != 0) goto B133;
        UnresolvedCall();

    B133:
        MusicUtility.GetCurrentVocalId(/* … */);
        Multiplay.MultiLiveUtility.GetLiveTypeEnum(/* … */);
        if (x21 == 0) goto B143;
        ScreenLayerCheerfulLiveCellPhone.SetupDifficultySelect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B143;
        ScreenLayerCheerfulLiveCellPhone.set_OnClickDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B143;
        ScreenLayerCheerfulLiveCellPhone.set_OnChangeVocalButton(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B143;
        ScreenLayerCheerfulLiveCellPhone.set_OnClickSetting(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B143;
        ScreenLayerCheerfulLiveCellPhone.set_OnClickReady(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B143;
        ScreenLayerCheerfulLiveCellPhone.set_OnClickCancel(/* … */);
        if (x0 == 0) goto B143;
        OriginalMemberButton.RemoveIcon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B143;
        UnresolvedCall();
        if (x0 == 0) goto B143;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B143;
        UnityEngine.GameObject.SetActive(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B38;
        if (x21 == 0) goto B143;
        _ = ApplicationLocalSettings.DefaultMusicType;
        if (w8 == 0) goto B37;
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 == 0) goto B38;

    B35:
        if (x0 == 0) goto B143;
        OriginalMemberButton.SetIcon(/* … */);
        goto B41;

    B37:
        UnresolvedCall();
        MusicUtility.TryGetMusicVideoCharactersFrom(/* … */);
        if (w0 != 0) goto B35;

    B38:
        if (x0 == 0) goto B143;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B143;
        UnityEngine.GameObject.SetActive(/* … */);

    B41:
        if (x0 == 0) goto B143;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B143;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B145;
        if (x21 == 0) goto B143;
        if (x0 == 0) goto B143;
        OriginalMemberButton.set_IsCheckOn(/* … */);

    B145:
        if (x22 == 0) goto B143;
        if (w8 != 0) goto B148;
        UnresolvedCall();

    B148:
        MusicUtility.GetCurrentVocalId(/* … */);
        if (x20 == 0) goto B143;
        LiveModeButton.SetupLiveMode(/* … */);
        if (x8 == 0) goto B143;
        if (x20 == 0) goto B143;
        // cmp w8, #1
        if (ArmCondition.LT) goto B109;

    B107:
        if (x0 == 0) goto B143;
        MultiLiveFinalConfirmationPlayerCell.ShowSelectDifficulty(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B107;

    B109:
        if (x8 == 0) goto B143;
        if (x20 == 0) goto B143;
        _ = CheerfulCarnival.CarnivalRoomBase.UniqueTeamId;
        CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B143;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B59:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B138;
        if ((w9 & (1UL << 0)) != 0) goto B110;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B64;
        goto B65;

    B110:
        if ((w9 & (1UL << 0)) != 0) goto B65;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B78;
        CP.Realtime.Room.GetPlayer(/* … */);
        if (x0 == 0) goto B59;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B80;
        MultiLive.MultiLiveRoomBase.GetSelectedDifficulty(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B81;
        CheerfulCarnival.MatchingRoom.GetReadyFinal(/* … */);
        if (x22 == 0) goto B79;
        CheerfulCarnival.MatchingRoomPartyView.SetupDifficulty(/* … */);
        goto B59;

    B138:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B139:
        Multiplay.MultiLiveUtility.GetCurrentMusicBundleName(/* … */);
        UnresolvedCall();
        CheerfulCarnival.MatchingScreenSelectDifficulty.UpdatePrepareDisplay(/* … */);
        if (w8 != 0) goto B140;
        UnresolvedCall();

    B140:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B143;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B143;
        ScreenLayerStamp.SetStampSize(/* … */);
        return;

    B143:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        goto B84;

    B78:
        UnresolvedCall();
        goto B84;

    B79:
        UnresolvedCall();
        goto B84;

    B80:
        UnresolvedCall();
        goto B84;

    B81:
        UnresolvedCall();
        goto B84;

    B82:
        UnresolvedCall();
        goto B84;

    B83:
        UnresolvedCall();

    B84:
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B139;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TransitionLoading()
    {
        // Async MoveNext: 1908 bytes, 144 blocks, 51 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.CheerfulCarnival.CarnivalRoomBase.GetVersusRoomMembers x1
        // Async call: Sekai.CheerfulCarnival.CarnivalRoomBase.get_UniqueTeamId x1
        // Async call: Sekai.CheerfulCarnival.MatchingScreenSelectDifficulty.SetupBootData x1
        // Async call: Sekai.CheerfulCarnival.ScreenLayerCheerfulCarnivalMatchingRoom.HideComponent x1
        // Async call: Sekai.MasterMusicDifficulty.get_MusicDifficulty x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.StopCountDownTimer x1
        // Async call: Sekai.MultiLive.MultiLiveRoomBase.StopDisconnectCountDownTimer x1
        // Async call: Sekai.MultiLiveMatchingRoomPlayerCell.PlayScreenOutTween x1
        // Async call: Sekai.Multiplay.MultiLiveUtility.HideCountDown x1
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService..ctor x1
        // Async call: Sekai.MusicPlayHistory.MusicPlayHistoryService.AddPlayHistory x1
        // Async call: Sekai.Service.HonorMissionDataService.StampUseHistory x1
        // Async call: Sekai.Service.MultiLiveDataService.LoadComboCutin x1
        // Async call: Sekai.UI.BoostRecoveryDialog.CancelBoostRecoveryDialog x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Generated implementations: 2, 1920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void UpdatePrepareDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B10;
        CheerfulCarnival.MatchingRoom.GetReadyFinal(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenLayerCheerfulLiveCellPhone.SwitchFinalConfirmButtonState);

    B10:
        UnresolvedCall();
    }

}
