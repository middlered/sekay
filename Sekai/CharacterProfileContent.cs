// Sekai.CharacterProfileContent
namespace Sekai;

class CharacterProfileContent
{
    public CharacterProfileContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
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
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<PostUserStoryAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UIPartsSpineCharacterViewer.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<Service.StoryDataService>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void OnClickStoryButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnExitStartScenario()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x20 == 0) goto B15;
        ScreenLayerHeader.ShowScreen(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B15:
        UnresolvedCall();
    }

    private IEnumerator OnExitStartScenarioCore()
    {
        // Generated implementations: 6, 476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnExitedScenario()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishedEpisodeAPI(APICore<EmptyRequest, UserStoryResponse> apiCore)
    {
        if (x1 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void PlayScenario(bool existsVoice)
    {
        // Generated implementations: 2, 280 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B44;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x22 == 0) goto B44;
        ScreenLayerHeader.HideScreen(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;

    B15:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B44;
        ScreenLayerWorldmap.Hide(/* … */);

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        UserDataManager.GetCharacterProfileEpisodeStatus(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B44;
        UnresolvedCall();
        if (x8 == 0) goto B44;
        if (w8 == 0) goto B38;
        AssetBundleNames.GetProfileStoryScenarioBundleName(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B39;

    B34:
        if (x8 == 0) goto B44;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        AssetBundleNames.GetProfileStoryVoiceBundleName(/* … */);
        goto B40;

    B38:
        UnresolvedCall();
        AssetBundleNames.GetProfileStoryScenarioBundleName(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B34;

    B39:

    B40:
        ScreenLayerScenario.SetupScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B44;
        _ = UserEpisodeStatus.Status;
        // cmp w8, #1
        if (ArmCondition.HI) goto B43;
        TailCall(Sekai.CharacterProfileContent.ExecuteEpisodeAPI);

    B43:
        return;

    B44:
        UnresolvedCall();
    }

    public void Setup(MasterCharacterProfile profile)
    {
        // Generated implementations: 3, 372 bytes total.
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

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B34;
        // cmp w23, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w23, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);
        goto B21;

    B10:
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        System.Enum.ToString(/* … */);

    B21:
        // cmp w23, #1
        CharacterProfileContent.SetupCharacterBaseView(/* … */);
        if (x0 == 0) goto B34;
        CharacterProfileUnitBaseView.Setup(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetCharacterTrimAssetBundlelName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B34;
        UI.UITextureLoader.LoadSync(/* … */);
        AssetBundleNames.GetCharacterLabelVerticalAssetBundlelName(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B34;
        UI.UITextureLoader.LoadSync(/* … */);
        AssetBundleNames.GetCharacterFullNameLineAssetBundleName(/* … */);
        AssetBundleNames.GetCharacterFullNameLineFileName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B34;
        UI.UITextureLoader.LoadSync(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x23 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        UIPartsLogoThumbnail.Setup(/* … */);
        CharacterProfileContent.UpdateStoryButtonState(/* … */);
        if (x0 == 0) goto B34;
        UIPartsSpineCharacterViewer.Setup(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    private void SetupCharacterBaseView(int characterId, bool isVSinger)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0
        if (x20 == 0) goto B7;
        CharacterProfileBaseView.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void ShowStoryDialog()
    {
        // Async MoveNext: 1148 bytes, 68 blocks, 21 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetProfileStoryScenarioBundleName x1
        // Async call: Sekai.AssetBundleNames.GetProfileStoryVoiceBundleName x1
        // Async call: Sekai.CharacterProfileContent.PlayScenario x2
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StoryReadConfirmDialog.SetupAsync x1
        // Async call: Sekai.UserDataManager.GetCharacterProfileEpisodeStatus x1
        // Async call: Sekai.UserEpisodeStatus.get_StoryType x1
        // Generated implementations: 2, 1160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void StoryEndLogCallBack(UserStoryLogSetting setting)
    {
        if (x0 == 0) goto B2;
        Service.StoryDataService.SendLog(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public void UnloadAssets()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetCharacterTrimAssetBundlelName(/* … */);
        if (x20 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetCharacterTrimAssetBundlelName(/* … */);
        if (x20 == 0) goto B10;

    B6:
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetCharacterLabelVerticalAssetBundlelName(/* … */);
        if (x20 == 0) goto B10;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        if (x20 == 0) goto B10;
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UIPartsSpineCharacterViewer.Destroy);

    B10:
        UnresolvedCall();
    }

    private void UpdateStoryButtonState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = ScreenLayerCharacterProfile.currentProfile;
        if (x20 == 0) goto B9;
        // cmp x0, x8
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    public MasterCharacterProfile get_masterCharacterProfile()
    {
        return Result();
    }

    private void set_masterCharacterProfile(MasterCharacterProfile value)
    {
        TailCall(Unresolved);
    }

}
