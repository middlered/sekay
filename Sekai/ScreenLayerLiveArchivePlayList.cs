// Sekai.ScreenLayerLiveArchivePlayList
namespace Sekai;

class ScreenLayerLiveArchivePlayList
{
    public ScreenLayerLiveArchivePlayList()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private string GetLiveCategoryTitleTextByPaidVirtualLiveType(PaidVirtualLiveType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w19, #1
        if (ArmCondition.GT) goto B18;
        if (w19 == 0) goto B6;
        // cmp w19, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B7;
        goto B11;

    B18:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w19, #3
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B7;
        goto B11;

    B6:
        if (w8 == 0) goto B11;

    B7:
        TailCall(Sekai.WordingManager.Get);

    B8:
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private MasterPaidVirtualLive[] GetSortedPaidVirtualLiveList(MasterPaidVirtualLive[] list)
    {
        // Generated implementations: 4, 256 bytes total.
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

    B2:
        if (x8 == 0) goto B34;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B7:
        if (w8 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        if (x20 != 0) goto B33;
        goto B30;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B29:
        UnresolvedCall();
        if (x20 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B34:
        UnresolvedCall();
    }

    private UniTask GoToVirtualLiveScene(MasterVirtualLive virtualLiveMaster)
    {
        // Async MoveNext: 2880 bytes, 170 blocks, 61 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.AdditionalDownloadConfirmDialog.Setup x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetBundleManager.get_TotalDownloadFileSize x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.get_IsDisconnected x1
        // Async call: Sekai.VirtualLiveArchivePlayList.EnabledPlayButton x1
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameList x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: System.Action..ctor x6
        // Async call: System.Delegate.Remove x2
        // Async call: System.Double.ToString x1
        // Async call: System.Math.Round x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 11, 6784 bytes total.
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

    private void GotoPaidVirtualLiveShop(PaidVirtualLiveType paidVirtualLiveType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B11;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;
        goto B20;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;

    B15:
        UnresolvedCall();

    B16:

    B17:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B20:
        UnresolvedCall();
    }

    private void GotoStreamingPlay(MasterPaidVirtualLive paidVirtualLive)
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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B11;
        // cmp x9, x1
        if (ArmCondition.NE) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x19 != 0) goto B12;
        goto B15;

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x19 == 0) goto B15;

    B12:
        UnresolvedCall();
        CallConstructor<ScreenLayerStreamingLiveArchivePlayConfirm.BootArgs>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    public void OnClickBackUIScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B12;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;
        goto B20;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B13:
        ScreenManager.BackUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B18;
        // cmp x9, x1
        if (ArmCondition.NE) goto B17;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B19;

    B17:
        UnresolvedCall();

    B18:

    B19:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetBundleManager.StopDownloadCoroutine);

    B4:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetBundleManager.StopDownloadCoroutine);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 4 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<PaidVirtualLivePlayListFilterData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B15;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B17;

    B15:
        UnresolvedCall();

    B16:

    B17:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UIPartsSortOrder.Setup(/* … */);
        ScreenLayerLiveArchivePlayList.SetupTab(/* … */);
        TailCall(Sekai.ScreenLayerLiveArchivePlayList.SetupView);

    B20:
        UnresolvedCall();
    }

    private void OnSelectCellTabList(UIPartsTabListCellBase.ViewData cell)
    {
        if (x1 == 0) goto B3;
        ScreenLayerLiveArchivePlayList.GetLiveCategoryTitleTextByPaidVirtualLiveType(/* … */);
        if (x20 == 0) goto B3;
        UI.CustomTextMesh.SetText(/* … */);
        TailCall(Sekai.ScreenLayerLiveArchivePlayList.SetupView);

    B3:
        UnresolvedCall();
    }

    private void PlayPaidVirtualLive(MasterVirtualLive masterVirtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<VirtualLiveReturnMenuData>(/* … */);
        if (x21 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupTab()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<LiveArchivePlayListTabListCell.LiveArchivePlayListCellViewData>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<LiveArchivePlayListTabListCell.LiveArchivePlayListCellViewData>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<LiveArchivePlayListTabListCell.LiveArchivePlayListCellViewData>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<LiveArchivePlayListTabListCell.LiveArchivePlayListCellViewData>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        ScreenLayerLiveArchivePlayList.GetLiveCategoryTitleTextByPaidVirtualLiveType(/* … */);
        if (x21 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B14;
        UIPartsTabList.Initialize(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupView()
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
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        PaidVirtualLiveUtility.FilteredArchivePlayList(/* … */);
        ScreenLayerLiveArchivePlayList.GetSortedPaidVirtualLiveList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.VirtualLiveArchivePlayList.Setup);

    B13:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        PaidVirtualLiveUtility.FilteredArchivePlayList(/* … */);
        ScreenLayerLiveArchivePlayList.GetSortedPaidVirtualLiveList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        TailCall(Sekai.StreamingLiveArchivePlayList.Setup);

    B20:
        UnresolvedCall();
    }

    private void ShowPaidVirtualLivePlayListFilterDialog()
    {
        // Generated implementations: 2, 728 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B10;
        // cmp x9, x1
        if (ArmCondition.NE) goto B9;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B11;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        TailCall(Sekai.PaidVirtualLivePlayListFilterDialog.Setup);

    B14:
        UnresolvedCall();
    }

}
