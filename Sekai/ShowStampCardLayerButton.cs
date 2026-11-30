// Sekai.ShowStampCardLayerButton
namespace Sekai;

class ShowStampCardLayerButton
{
    public ShowStampCardLayerButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool HasReceiveReward()
    {
        // Generated implementations: 2, 52 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UserDataManager.GetPanelMissionCampaign(/* … */);
        if (x0 == 0) goto B7;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:

    B7:
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B46;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B46;
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B14;

    B13:
        // cmp x28, x8
        if (ArmCondition.GE) goto B7;

    B14:
        if (x22 == 0) goto B13;
        MasterDataManager.GetMasterPanelMissionSheetInSession(/* … */);
        if (x0 == 0) goto B46;
        if (x25 != 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x25 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x25 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B29;

    B28:
        // cmp w21, w8
        if (ArmCondition.GE) goto B35;

    B29:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B28;
        _ = UserMissionStatus.MissionStatus;
        if (w0 == 0) goto B40;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        goto B28;

    B34:

    B35:
        if (x8 == 0) goto B46;
        // cmp w26, w8
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B46;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B46;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B13;

    B40:
        goto B7;

    B41:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B43:
        if (x10 != 0) goto B46;
        if (ArmCondition.NE) goto B43;
        goto B6;

    B46:
        UnresolvedCall();
    }

    private bool IsClearAllMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UserDataManager.GetPanelMissionCampaign(/* … */);
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B8:
        if (x23 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B14;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.NE) goto B15;
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B13:

    B14:
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private UniTaskVoid LoadButtonIconAsync(Action onLoadFinished, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1112 bytes, 63 blocks, 20 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetStampMissionButtonIconBundleName x1
        // Async call: Sekai.AssetBundleNames.GetStampMissionButtonIconPath x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Debug.LogError x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x20 == 0) goto B8;

    B3:
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        goto B4;
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo info)
    {
        // Async MoveNext: 1312 bytes, 79 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleNames.GetStampMissionAssetName x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.ShowStampCardLayerButton.ShowStampMissionLayer x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnLoadButtonIconFinished()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Setup(Action callBack)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        _ = TutorialManager.IsTutorial;
        if (w0 != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterPanelMissionInSession(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B17;
        // cmp w9, w8
        if (ArmCondition.NE) goto B17;
        ShowStampCardLayerButton.HasReceiveReward(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        ShowStampCardLayerButton.ShowStampMissionIcon(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        goto B16;

    B13:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;

    B16:
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        ShowStampCardLayerButton.HasReceiveReward(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        ShowStampCardLayerButton.ShowStampMissionIcon(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void ShowAttentionBadgeIfNeeded(bool hasReceiveReward)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void ShowNetworkErrorDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowStampMissionIcon(bool hasReceiveReward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ShowStampCardLayerButton.IsClearAllMission(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.IsStampMissionProgressInSession(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B11;
        if (w20 == 0) goto B12;
        if (x0 == 0) goto B13;

    B10:
        CallIndirect(x9);

    B11:
        return;

    B12:
        if (x0 != 0) goto B10;

    B13:
        UnresolvedCall();
    }

    private void ShowStampMissionLayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B6:
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
    }

    private void ShowStampMissionScreen()
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B2:
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B21;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterPanelMissionInSession(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B22;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Extensions.ApplicationLocalSettingsExtensions.SaveToStorage(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetStampMissionAssetName(/* … */);
        AssetBundleNames.GetStampMissionSoundAssetName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B32;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B34;
        ScreenManager.DisableTapScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x21 == 0) goto B34;
        AssetBundleManager.StartBundleListDownload(/* … */);
        goto B33;

    B19:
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
        if (w8 != 0) goto B2;

    B20:
        UnresolvedCall();
        _ = UnityEngine.Application.internetReachability;
        if (w0 != 0) goto B3;

    B21:
        TailCall(Sekai.ShowStampCardLayerButton.ShowNetworkErrorDialog);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x23 != 0) goto B30;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B34;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B33;

    B32:
        ShowStampCardLayerButton.ShowStampMissionLayer(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    private void UpdateAccessoryView()
    {
        ShowStampCardLayerButton.HasReceiveReward(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ShowStampCardLayerButton.ShowStampMissionIcon);

    B3:
        UnresolvedCall();
    }

}
