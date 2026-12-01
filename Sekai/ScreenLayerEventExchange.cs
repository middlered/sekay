// Sekai.ScreenLayerEventExchange
namespace Sekai;

class ScreenLayerEventExchange
{
    public ScreenLayerEventExchange()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerExchangeBase<object>..ctor);
    }

    private static MultipleExchangeDialog.InjectData BuildMultiExchangeData(EventExchange exchangeData)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B22;
        if (x0 == 0) goto B22;
        UserDataManager.GetUserEventExchange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterEventExchangeSummary(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterEvent(/* … */);
        Utility.EventItemUtility.GetUserEventItemByEventIdAndCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterEventItemByEventIdAndCharacterId(/* … */);
        if (x23 == 0) goto B10;
        goto B11;

    B10:

    B11:
        EventUtility.GetEventIconAssetPath(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x10 == 0) goto B22;
        if (x20 == 0) goto B22;
        if (x25 == 0) goto B17;
        if (x25 != 0) goto B21;
        goto B18;

    B17:

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);

    B21:
        // cmp w26, #0
        UnresolvedCall();
        CallConstructor<MultipleExchangeDialog.InjectData>(/* … */);
        return Result();

    B22:
        UnresolvedCall();
    }

    private void CreateGetCostumeDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B17;
        goto B9;

    B7:
        UnresolvedCall();
        DialogUtility.ShowGetCostumeDialog(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        if (x8 == 0) goto B17;

    B9:
        if (x8 == 0) goto B17;
        // cmp w22, w9
        if (ArmCondition.GE) goto B4;
        if (x20 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<EventExchangeCell.ViewData> CreateItemList(MasterEventExchangeSummary masterSummary, Nullable<int> characterId)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        ExchangeShopUtility.CreateExchangeCellViewDataList(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B7;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UserDataManager.GetUserEventExchange(/* … */);
        if (x0 != 0) goto B6;
        // cmp w20, w8
        if (ArmCondition.LT) goto B7;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B19:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign ErrorHandledExchange(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x199
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B10:
        return Result();

    B9:
        UnresolvedCall();
    }

    private int GetLastSelectedCharacterTabIndex(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    protected override List<EventExchangeTabCellData> GetLeftTabData()
    {
        // Generated implementations: 2, 84 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B36;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B42;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B42;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B37;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<EventExchangeShop.Data.EventExchangeTabCellData>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        goto B9;

    B22:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (w8 == 0) goto B60;
        if (x1 != 0) goto B62;
        goto B27;

    B60:
        UnresolvedCall();
        if (x1 != 0) goto B62;

    B27:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B62:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B34;
        if (x20 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B34:
        if (x23 == 0) goto B42;
        UnresolvedCall();

    B36:
        return Result();

    B37:
        UnresolvedCall();
        goto B41;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsNullOpenedItemExchange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 1976 bytes, 133 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.TrySetResult x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x2
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.ScreenLayerEventExchange.<>n__0 x1
        // Async call: Sekai.ScreenLayerEventExchange.PostProcessDownload x1
        // Async call: Sekai.ScreenLayerEventExchange.SetUserAssetBundleNames x1
        // Async call: Sekai.ScreenLayerLoading.SetupFileListDownload x1
        // Async call: Sekai.ScreenLayerLoading.StartDownload x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickCell(EventExchangeCell cell)
    {
        // Async MoveNext: 1780 bytes, 112 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AdRewardManager.DisplayAd x1
        // Async call: Sekai.EventExchangeCardConfirmDialog.Setup x1
        // Async call: Sekai.MultipleExchangeDialog.Setup x1
        // Async call: Sekai.ScreenLayerEventExchange.BuildMultiExchangeData x1
        // Async call: Sekai.ScreenLayerEventExchange.getSelectedCharacterTabCharacterId x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 3, 2096 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickCharacterTab(int tabIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ScreenLayerEventExchange.RefreshListView(/* … */);
        if (w9 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        if (x0 == 0) goto B11;
        ScreenLayerHeader.InitializeExtension(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickDialogOK()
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
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x8 == 0) goto B12;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<PutUserEventExchangeAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B12:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        ScreenLayerEventExchange.PostProcessDownload(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.ReleaseLoadingScreen);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnExecutedExchangeAPICallBackResponce(APICore<EmptyRequest, UserEventExchangeResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UIUtility.ShowRewardDialog(/* … */);
        TailCall(Sekai.ScreenLayerEventExchange.UpdateSelectTabCellDataRelation);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnFinishedExchangeResultDialog()
    {
        TailCall(Sekai.ScreenLayerEventExchange.CreateGetCostumeDialog);
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 492 bytes total.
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
        ScreenLayerExchangeBase<object>.OnInitComponent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<ScreenLayerEventExchange.<>c__DisplayClass17_0>(/* … */);
        WorldBloomChapterUtility.GetCurrentChapterCharacterId(/* … */);
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        WorldBloomChapterUtility.CollectCharacterTabCellViewData(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;

    B12:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B14:
        ScreenLayerEventExchange.UpdateSelectTabCellDataRelation(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnInitializeExchangeHeader(HeaderExtensionBase extention)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        // cmp w8, #4
        if (ArmCondition.NE) goto B12;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B15;
        if (x19 == 0) goto B24;
        goto B14;

    B12:
        if (x19 == 0) goto B24;

    B14:
        TailCall(Sekai.EventItemHeaderExtension.Setup);

    B15:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        WorldBloomChapterUtility.CollectCharacterTabCellViewData(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x22 == 0) goto B24;
        // cmp w0, #0
        // cmp w8, w9
        if (ArmCondition.HS) goto B25;
        if (x8 == 0) goto B24;
        if (x19 == 0) goto B24;
        EventItemHeaderExtension.Setup(/* … */);
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    protected override void OnSelectTabCell(EventExchangeTabCellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        ScreenLayerExchangeBase<object>.OnSelectTabCell(/* … */);
        TailCall(Sekai.ScreenLayerEventExchange.UpdateSelectTabCellDataRelation);
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B9;
        EventExchangeCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    private void OnSetupCellTabList(UIPartsTabListCellBase cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(UnityEngine.Transform.set_localScale);

    B14:
        if (x8 == 0) goto B16;

    B16:
        UnresolvedCall();
    }

    private void PostProcessDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshListView()
    {
        // Generated implementations: 1, 28 bytes total.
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
        ScreenLayerEventExchange.getSelectedCharacterTabCharacterId(/* … */);
        if (x8 == 0) goto B54;
        ScreenLayerEventExchange.CreateItemList(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B54;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B8:
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (w9 == 0) goto B57;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        goto B46;

    B57:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        goto B46;

    B15:
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        // cmp w8, #1
        // ccmp x21, #0, #4, eq
        if (ArmCondition.EQ) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w21, w23
        if (ArmCondition.NE) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<EventExchangeCell.ViewData>(/* … */);
        if (x21 == 0) goto B54;
        if (x8 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<EventExchange>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        AdRewardManager.GetDailyCount(/* … */);
        _ = EventExchangeCell.ViewData.IsSoldOut;
        if (w0 == 0) goto B38;
        if (w8 == 0) goto B39;
        if (x23 == 0) goto B40;

    B36:
        if (x22 != 0) goto B43;
        goto B54;

    B38:
        goto B44;

    B39:
        UnresolvedCall();
        if (x23 != 0) goto B36;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B54;

    B43:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B52;

    B44:
        if (x0 == 0) goto B54;

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);

    B46:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x19 == 0) goto B54;
        UI.ListView.SetContentPosition(/* … */);
        return;

    B52:
        if (x0 == 0) goto B54;
        goto B45;

    B54:
        UnresolvedCall();
    }

    private void SetUserAssetBundleNames()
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
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        EventUtility.GetOpenedMasterEventExchangeSummaryMap(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetEventLogoBundleName(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        goto B10;

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void SetupHeader()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenLayerHeader.UpdateExtensionHeader);

    B8:
        UnresolvedCall();
    }

    private void UpdateSelectTabCellDataRelation()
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

    B2:
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B51;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B72;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B21;

    B10:
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B74;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        WorldBloomChapterUtility.CollectCharacterTabCellViewData(/* … */);
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x21 == 0) goto B77;
        // cmp w0, #0
        UI.UIPartsFlexibleTabGroup<object>.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B80;
        UnityEngine.GameObject.SetActive(/* … */);

    B21:
        if (x0 == 0) goto B52;
        _ = UnityEngine.RectTransform.offsetMax;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        _ = UnityEngine.GameObject.activeSelf;
        if (x0 == 0) goto B55;
        // cmp w8, #0
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        ScreenLayerEventExchange.RefreshListView(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B57;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x21 == 0) goto B58;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B67;

    B34:
        if (w8 == 0) goto B59;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B68;

    B37:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B60;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B69;

    B40:
        // cmp w8, #2
        if (ArmCondition.LS) goto B61;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B70;

    B43:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B62;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B46:
        // cmp w8, #4
        if (ArmCondition.LS) goto B63;
        UnresolvedCall();
        if (x20 == 0) goto B64;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B50;
        ScreenLayerHeader.InitializeExtension(/* … */);

    B50:
        return;

    B51:
        UnresolvedCall();
        goto B128;

    B52:
        UnresolvedCall();
        goto B128;

    B53:
        UnresolvedCall();
        goto B128;

    B54:
        UnresolvedCall();
        goto B128;

    B55:
        UnresolvedCall();
        goto B128;

    B56:
        UnresolvedCall();
        goto B128;

    B57:
        UnresolvedCall();
        goto B128;

    B58:
        UnresolvedCall();
        goto B128;

    B59:
        UnresolvedCall();
        goto B128;

    B60:
        UnresolvedCall();
        goto B128;

    B61:
        UnresolvedCall();
        goto B128;

    B62:
        UnresolvedCall();
        goto B128;

    B63:
        UnresolvedCall();
        goto B128;

    B64:
        UnresolvedCall();
        goto B128;

    B65:
        UnresolvedCall();
        goto B128;

    B66:
        UnresolvedCall();
        goto B128;

    B67:
        UnresolvedCall();
        UnresolvedCall();
        goto B128;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        goto B128;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        goto B128;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        goto B128;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        goto B128;

    B72:
        UnresolvedCall();
        goto B128;

    B73:
        UnresolvedCall();
        goto B128;

    B74:
        UnresolvedCall();
        goto B128;

    B75:
        UnresolvedCall();
        goto B128;

    B76:
        UnresolvedCall();
        goto B128;

    B77:
        UnresolvedCall();
        goto B128;

    B78:
        UnresolvedCall();
        goto B128;

    B79:
        UnresolvedCall();
        goto B128;

    B80:
        UnresolvedCall();
        goto B128;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B123;
        UnresolvedCall();

    B123:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B129;
        ScreenManager.BackUIScreen(/* … */);
        goto B50;

    B127:
        UnresolvedCall();
        UnresolvedCall();

    B128:

    B129:
        UnresolvedCall();
        UnresolvedCall();

    B130:
        UnresolvedCall();
        UnresolvedCall();
    }

    private Nullable<int> getSelectedCharacterTabCharacterId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B18;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B22:
        return Result();

    B7:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        WorldBloomChapterUtility.CollectCharacterTabCellViewData(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x20 == 0) goto B18;
        // cmp w0, #0
        // cmp w8, w9
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B18;
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
