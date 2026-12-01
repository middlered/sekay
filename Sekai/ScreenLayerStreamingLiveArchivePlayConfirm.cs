// Sekai.ScreenLayerStreamingLiveArchivePlayConfirm
namespace Sekai;

class ScreenLayerStreamingLiveArchivePlayConfirm
{
    public ScreenLayerStreamingLiveArchivePlayConfirm()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void GoToShop()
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
        CallConstructor<ScreenLayerLiveArchiveShop.BootArgs>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B20:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B6:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B14;
        // cmp w12, w10
        if (ArmCondition.HS) goto B15;
        // cmp w12, w10
        if (ArmCondition.LO) goto B16;

    B13:
        // cmp x10, x9
        goto B17;

    B14:
        goto B17;

    B15:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B13;

    B16:

    B17:
        UnresolvedCall();

    B18:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B19:
        UnresolvedCall();
    }

    public void OnClickBackUIScreen()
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
        ScreenManager.BackUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        return;

    B9:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetBundleManager.StopDownloadCoroutine(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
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
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B40;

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B40;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B17;
        // cmp x9, x1
        if (ArmCondition.NE) goto B16;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B18;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterPaidVirtualLivesByVirtualLiveId(/* … */);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x1 != 0) goto B46;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B40;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.GetPaidVirtualLiveKeyVisual(/* … */);
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B40;
        if (x21 == 0) goto B40;
        UI.UITextureLoader.LoadSync(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B41;
        if (x21 == 0) goto B40;
        ScreenLayerStreamingLiveArchivePlayConfirm.SetupBg(/* … */);
        ScreenLayerStreamingLiveArchivePlayConfirm.SetupPartSelectTab(/* … */);
        ScreenLayerStreamingLiveArchivePlayConfirm.UpdateView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    private void OnPlayButton(MasterStreamingLiveArchive masterStreamingLiveArchive)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.ScreenLayerStreamingLiveArchivePlayConfirm.PlayStreamingLive);
    }

    private void PlayStreamingLive(int chapterId, MasterStreamingLiveArchive masterStreamingLiveArchive, float archiveStartSeconds = 0)
    {
        // Generated implementations: 4, 2064 bytes total.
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
        if (x19 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadStreamingLiveAssetBundleList(/* … */);
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadSizeStreamingLiveArchiveAssets(/* … */);
        if (x21 == 0) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B21;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B33;
        goto B21;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        ScreenManager.DisableTapScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B28;
        // cmp x9, x1
        if (ArmCondition.NE) goto B21;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B29;

    B21:
        UnresolvedCall();

    B22:

    B33:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B32;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        System.Math.Round(/* … */);
        System.Double.ToString(/* … */);
        if (x19 == 0) goto B32;
        AdditionalDownloadConfirmDialog.Setup(/* … */);
        return;

    B28:

    B29:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.DownloadStreamingLiveArchiveAssets);

    B32:
        UnresolvedCall();
    }

    private UniTask PreLoad(MasterPaidVirtualLive paidVirtualLive)
    {
        // Async MoveNext: 960 bytes, 52 blocks, 18 conditional branches.
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Generated implementations: 2, 972 bytes total.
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

    private void SetupBg(string backgroundAssetbundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetPaidVirtualLiveBackground(/* … */);
        if (x21 != 0) goto B20;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetPaidVirtualLiveBackground(/* … */);
        if (x21 == 0) goto B19;

    B20:
        UI.UITextureLoader.LoadSync(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B18;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupPartSelectTab(MasterPaidVirtualLive[] paidVirtualLiveList, int initIndex = 0)
    {
        // Generated implementations: 2, 804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.ScreenLayerStreamingLiveArchivePlayConfirm.UpdateAllTabCell);

    B4:
        UnresolvedCall();
    }

    private void ShowPaidStreamingLivePlayConfirmDialog(float archiveStartSeconds, int chapterId, string chapterName, MasterStreamingLiveArchive masterStreamingLiveArchive)
    {
        // Generated implementations: 3, 1000 bytes total.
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
        if (x21 == 0) goto B14;
        UnresolvedCall();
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
        if (ArmCondition.EQ) goto B15;

    B9:
        UnresolvedCall();

    B10:

    B15:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B14;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        PaidStreamingLivePlayConfirmDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    private void ShowStreamingLiveArchiveInfoDialog(MasterStreamingLiveArchive masterStreamingLiveArchive)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.StreamingLiveArchiveInfoDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void UpdateAllTabCell(int selectedIndex)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private void UpdateView(int paidVirtualLiveId, int virtualLivePart)
    {
        // Generated implementations: 4, 624 bytes total.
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
        if (x20 == 0) goto B25;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.HasUserPaidVirtualLive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterStreamingLiveArchiveByVirtualLiveIdAndPart(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        PaidLiveSuspendedCacheData.GetData(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B13;
        if (x8 != 0) goto B14;
        goto B25;

    B11:
        if (x8 != 0) goto B14;
        goto B25;

    B13:
        if (x8 == 0) goto B25;

    B14:
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B25;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        FixedSizeReuseScroller.Refresh(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        CallConstructor<StreamingLiveInfoViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B25;
        TailCall(Sekai.StreamingLiveInfoView.Setup);

    B25:
        UnresolvedCall();
    }

}
