// Sekai.SideStoryCell
namespace Sekai;

class SideStoryCell
{
    public SideStoryCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void DesableThumbnailLongTapCallback()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsCardThumbnail.SetEnableLongPress);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void EnableThumbnailLongTapCallback()
    {
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsCardThumbnail.SetEnableLongPress);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteEpisodeAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B5;
        _ = MasterCardEpisodeModel.Id;
        UnresolvedCall();
        CallConstructor<PostUserStoryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    private void ExecuteEpisodeCostAPI(string releaseType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserStoryRequest>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterCardEpisodeModel.Id;
        UnresolvedCall();
        CallConstructor<PostUserStoryCostAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private string GetFullTitle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B11;

    B6:
        System.String.Format(/* … */);
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B11;
        _ = MasterGameCharacter.FullName;
        if (x20 == 0) goto B11;
        System.Text.StringBuilder.Append(/* … */);
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private string GetPrefixTitle()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void OnClickEpisodeReadConfirmDialogPlayExistVoice()
    {
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        SideStoryCell.ExecuteEpisodeAPI(/* … */);

    B2:
        TailCall(Sekai.SideStoryCell.PlayScenario);
    }

    private void OnClickEpisodeReadConfirmDialogPlayNoneVoice()
    {
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        SideStoryCell.ExecuteEpisodeAPI(/* … */);

    B2:
        TailCall(Sekai.SideStoryCell.PlayScenario);
    }

    private void OnClickOKEpisodeUnlockConfirmDialog(string releaseType)
    {
        TailCall(Sekai.SideStoryCell.ExecuteEpisodeCostAPI);
    }

    private void OnEndLog(UserStoryLogSetting setting)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B12;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        _ = MasterCardEpisodeModel.Id;
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterCardEpisodeModel.Id;
        UserStoryLogSettingExtensions.RegisterPlayedEpisodeBackgroundMusicMasters(/* … */);
        TailCall(Sekai.SideStoryCell.StoryEndLogCallBack);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnErrorEpisodeAPI()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailCall(Sekai.HeaderUtility.ShowHeader);
    }

    private void OnExitStartScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask OnExitStartScenarioCore()
    {
        // Async MoveNext: 2636 bytes, 173 blocks, 65 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.CardThumbnailViewDataBase..ctor x1
        // Async call: Sekai.CardTotalPowerChangeSubWindowDialog.Setup x1
        // Async call: Sekai.CardUtility.GetEpisodeReadBonus x1
        // Async call: Sekai.CardUtility.GetTotalPower x2
        // Async call: Sekai.HeaderUtility.HideHeader x1
        // Async call: Sekai.HeaderUtility.ShowHeader x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Power1BonusFixed x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Power2BonusFixed x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Power3BonusFixed x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SideStoryCell.Setup x1
        // Async call: Sekai.SideStoryCell.ShowReadEpisodeRewardDialog x1
        // Async call: Sekai.UI.UIPartsEpisodeButton.SetActiveSkipBalloon x2
        // Async call: Sekai.UserCardEpisodeModel.get_IsSkipped x2
        // Async call: Sekai.UserCardModel..ctor x1
        // Async call: Sekai.UserDataManager.GetCard x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 4, 2820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnExitedScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnExitedScenarioCore()
    {
        // Async MoveNext: 716 bytes, 47 blocks, 15 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.APIManager.IsExecutingAPI x1
        // Async call: Sekai.ScreenLayerInsertNoti.Execute x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishedCardTotalPowerBonusDialog()
    {
        TailCall(Sekai.SideStoryCell.ShowReadEpisodeRewardDialog);
    }

    private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishedEpisodeCostAPI(APICore<UserStoryRequest, UserStoryCostResponse> apiCore)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B3;
        SideStoryCell.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B3:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnLongPressThumbnail(CardViewDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerCardDetail.DataShip>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
        UnresolvedCall();
    }

    private void PlayEpisodeCheck(MasterCardEpisodeModel masterCardEpisode, UserCardEpisodeModel userCardEpisode, bool isLockEpisode, bool isUnreadEpisode)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w23 == 0) goto B79;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B33;
        _ = MasterCardEpisodeModel.ReleaseConditionId;
        if (x22 == 0) goto B34;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B19;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B35;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = MasterCardEpisodeModel.CardEpisodePartType;
        if (x23 == 0) goto B36;
        StoryUnlockConfirmDialog.SetWordingEpisodeUnlockConfirmText(/* … */);
        _ = MasterCardEpisodeModel.Id;
        _ = MasterCardEpisodeModel.ScenarioId;
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetCardStoryScenarioBundleName(/* … */);
        _ = MasterCardEpisodeModel.Costs;
        if (x21 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        StoryUnlockConfirmDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B32;

    B79:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        goto B32;

    B19:
        UnresolvedCall();
        _ = MasterCardEpisodeModel.CardId;
        UnresolvedCall();
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B22:
        if (w8 == 0) goto B40;
        UnresolvedCall();
        _ = MasterCardEpisodeModel.Id;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B44;

    B25:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        _ = MasterCardEpisodeModel.ReleaseConditionId;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B28:
        // cmp w8, #2
        if (ArmCondition.LS) goto B42;
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
        goto B77;

    B34:
        UnresolvedCall();
        goto B77;

    B35:
        UnresolvedCall();
        goto B77;

    B36:
        UnresolvedCall();
        goto B77;

    B37:
        UnresolvedCall();
        goto B77;

    B38:
        UnresolvedCall();
        goto B77;

    B39:
        UnresolvedCall();
        goto B77;

    B40:
        UnresolvedCall();
        goto B77;

    B41:
        UnresolvedCall();
        goto B77;

    B42:
        UnresolvedCall();
        goto B77;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        goto B77;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        goto B77;

    B45:
        UnresolvedCall();
        UnresolvedCall();
        goto B77;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;
        goto B71;

    B71:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        CP.LogUtility.LogException(/* … */);
        goto B32;

    B76:
        UnresolvedCall();
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void PlayScenario(bool existsVoice)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B9;
        AssetBundleNames.GetCardStoryScenarioBundleName(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B10;

    B5:
        if (x0 == 0) goto B16;
        _ = MasterCardEpisodeModel.ScenarioId;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetCardStoryVoiceBundleName(/* … */);
        goto B11;

    B9:
        UnresolvedCall();
        AssetBundleNames.GetCardStoryScenarioBundleName(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B5;

    B10:

    B11:
        if (x0 == 0) goto B16;
        _ = MasterCardEpisodeModel.ScenarioId;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScenarioUtility.PlayScenario(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        CallIndirect(x9);

    B14:
        if (x8 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(MasterCard master, Action onFinishStory, Action onPlayStory)
    {
        // Generated implementations: 3, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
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

    B62:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        CallConstructor<UserCardModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B58;
        if (x0 != 0) goto B10;
        goto B58;

    B9:
        SideStoryCell.GetFullTitle(/* … */);
        if (x0 == 0) goto B58;

    B10:
        UI.CustomTextMesh.SetText(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterCardEpisodeByCardId(/* … */);
        if (x0 == 0) goto B15;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<MasterCardEpisodeModel>(/* … */);
        goto B16;

    B15:

    B16:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B58;
        if (x0 == 0) goto B58;
        MasterDataManager.GetMasterCardEpisodeByCardId(/* … */);
        if (x0 == 0) goto B21;
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<MasterCardEpisodeModel>(/* … */);
        goto B22;

    B21:

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B58;
        _ = UserCardModel.Exists;
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (x0 == 0) goto B58;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B58;
        CallIndirect(x9);
        if (x0 == 0) goto B58;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x0 == 0) goto B58;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B58;
        UIPartsCardThumbnail.set_VisibleNew(/* … */);
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B58;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        UnresolvedCall();
        if (x8 == 0) goto B58;
        // cmp w8, #3
        if (x8 == 0) goto B58;
        // cmp w8, #3
        if (x0 == 0) goto B58;
        _ = MasterCardEpisodeModel.Title;
        if (x0 == 0) goto B58;
        _ = UserCardEpisodeModel.IsReleased;
        if (x0 == 0) goto B58;
        _ = UserCardEpisodeModel.IsSkipped;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B58;
        UI.UIPartsEpisodeButton.Setup(/* … */);
        if (x0 == 0) goto B58;
        _ = MasterCardEpisodeModel.Title;
        if (x0 == 0) goto B58;
        _ = UserCardEpisodeModel.IsReleased;
        if (x0 == 0) goto B58;
        _ = UserCardEpisodeModel.IsSkipped;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B58;
        UI.UIPartsEpisodeButton.Setup(/* … */);
        goto B57;

    B42:
        if (x0 == 0) goto B58;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B45;
        _ = MasterCardEpisodeModel.Title;
        goto B46;

    B45:

    B46:
        UnresolvedCall();
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B58;
        UI.UIPartsEpisodeButton.Setup(/* … */);
        if (x0 == 0) goto B49;
        _ = MasterCardEpisodeModel.Title;
        goto B50;

    B49:

    B50:
        UnresolvedCall();
        CallConstructor<UI.UIPartsEpisodeButton.ViewData>(/* … */);
        if (x0 == 0) goto B58;
        UI.UIPartsEpisodeButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B58;
        if (x21 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B58;
        CallIndirect(x9);
        if (x0 == 0) goto B58;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);
        if (x0 == 0) goto B58;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B58;
        UIPartsCardThumbnail.set_VisibleNew(/* … */);

    B57:
        return;

    B58:
        UnresolvedCall();
    }

    private void ShowEpisodeReadConfirmDialog(bool justUnlock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        return;
    }

    private void ShowEpisodeReadConfirmDialogCore(bool justUnlock)
    {
        // Async MoveNext: 1384 bytes, 76 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetCardStoryScenarioBundleName x1
        // Async call: Sekai.AssetBundleNames.GetCardStoryVoiceBundleName x1
        // Async call: Sekai.MasterCardEpisodeModel.get_Id x1
        // Async call: Sekai.MasterCardEpisodeModel.get_ScenarioId x2
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SideStoryCell.ExecuteEpisodeAPI x2
        // Async call: Sekai.SideStoryCell.PlayScenario x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Generated implementations: 2, 1396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void ShowReadEpisodeRewardDialog()
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UIUtility.ShowRewardDialog(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void StoryEndLogCallBack(UserStoryLogSetting setting)
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        Service.StoryDataService.SendLog(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
    }

    public SideStoryCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsLock()
    {
        return Result();
    }

    public Action<SideStoryCell.ViewData> get_OnClickCell()
    {
        return Result();
    }

    public void set_OnClickCell(Action<SideStoryCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
