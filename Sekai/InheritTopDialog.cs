// Sekai.InheritTopDialog
namespace Sekai;

class InheritTopDialog
{
    public InheritTopDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public override void Close()
    {
        DialogBase.Close(/* … */);
        if (x0 == 0) goto B2;
        PlatformAuth.AccountAuthenticator.Dispose(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.PlatformAuth.AccountAuthenticator.Dispose);

    B4:
        return;
    }

    private UniTask<bool> ConfirmStoreAccountLinkageAsync(bool isLinkedStoreAccount, StoreAccountLinkagePlatformType platformType)
    {
        // Async MoveNext: 1228 bytes, 57 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.InheritTopDialog.ShowLinkageConfirmDialog x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> ConfirmStoreLinkageInherit(PostStoreAccountInheritAPIResponse response)
    {
        // Async MoveNext: 1360 bytes, 68 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.InheritConfirmDialog.InheritPlatformSetup x1
        // Async call: Sekai.InheritTopDialog.<>c__DisplayClass54_0..ctor x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 5, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private PostStoreAccountInheritAPI CreatePostStoreAccountInheritAPI(string idToken, bool isExecute, StoreAccountLinkagePlatformType platformType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PostStoreAccountInheritAPI>(/* … */);
        return Result();
    }

    private IAPICaller<AccountLinkageAPIRequest, AccountLinkageAPIResponse> CreatePutUserPlatformAPI(StoreAccountLinkagePlatformType platformType, string idToken)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B5;
        if (w20 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<PutAppleAccountLinkageAPI>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<PutGoogleAccountLinkageAPI>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private APIErrorHandleActionAssign ErrorHandledInheritPlatform(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x194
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

    private APIErrorHandleActionAssign ErrorHandledPlatformGamedata(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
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

    B2:
        if (x20 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w8, #0x199
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #0x194
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B16;
        InheritConfirmDialog.RegisterSetup(/* … */);
        UnresolvedCall();
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        UnresolvedCall();

    B14:
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private UniTask<bool> ExecuteAccountLinkageAPI(IAPICaller<AccountLinkageAPIRequest, AccountLinkageAPIResponse> apiCaller)
    {
        // Async MoveNext: 1288 bytes, 59 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteAccountUnlinkAPI(APICaller<EmptyRequest, AccountUnLinkAPIResponse> api)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private UniTask<GetStoreAccountInheritAPIResult> ExecuteGetPlatformInheritAPI(GetStoreAccountInheritAPI api)
    {
        // Async MoveNext: 1444 bytes, 64 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.set_ErrorHandlingMessageChange x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetStoreAccountInheritAPIResult..ctor x1
        // Async call: Sekai.InheritTopDialog.<>c__DisplayClass60_0..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 6, 2888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteLinkRelease()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<DeleteUserPlatformInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void ExecutePlatformAccountInherit()
    {
        // Generated implementations: 1, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B20;
        if (w8 != 0) goto B7;
        TailCall(Sekai.InheritTopDialog.ExecutePlatformInherit);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        TailCall(Sekai.SocialManager.GetSignature);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private void ExecutePlatformInherit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.EnableTapScreen(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.InheritTopDialog.GetRestrictInfo);

    B10:
        TailCall(Sekai.InheritTopDialog.InheritPlatform);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private UniTask ExecutePlatformLinkageInheritAsync(string idToken, StoreAccountLinkagePlatformType platformType)
    {
        // Async MoveNext: 1860 bytes, 94 blocks, 32 conditional branches.
        // Async call: AppLovinManager.InheritSuccessProgress x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.InheritLimitData.Delete x1
        // Async call: Sekai.InheritTopDialog.ConfirmStoreLinkageInherit x1
        // Async call: Sekai.InheritTopDialog.ExecuteStoreAccountInherit x1
        // Async call: Sekai.InheritTopDialog.GetStoreLinkageAccount x1
        // Async call: Sekai.InheritTopDialog.<>c__DisplayClass50_0..ctor x1
        // Async call: Sekai.MVOnlyDeckCacheData.InitMVOnlyDeckCache x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 3, 1912 bytes total.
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

    private UniTask ExecutePlatformLinkageProcessAsync(StoreAccountLinkagePlatformType platformType, string idToken)
    {
        // Async MoveNext: 1828 bytes, 87 blocks, 29 conditional branches.
        // Async call: Sekai.GetStoreAccountInheritAPI..ctor x1
        // Async call: Sekai.GetStoreAccountInheritAPIResult.get_ExistsLinkedGameData x1
        // Async call: Sekai.InheritTopDialog.ConfirmStoreAccountLinkageAsync x1
        // Async call: Sekai.InheritTopDialog.CreatePutUserPlatformAPI x1
        // Async call: Sekai.InheritTopDialog.ExecuteAccountLinkageAPI x1
        // Async call: Sekai.InheritTopDialog.ExecuteGetPlatformInheritAPI x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 2, 1840 bytes total.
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

    private UniTask<PostStoreAccountInheritAPIResult> ExecuteStoreAccountInherit(string idToken, UserRestrictInfo userRestrictInfo, StoreAccountLinkagePlatformType platformType)
    {
        // Async MoveNext: 1552 bytes, 72 blocks, 24 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.InheritTopDialog.CreatePostStoreAccountInheritAPI x1
        // Async call: Sekai.InheritTopDialog.<>c__DisplayClass55_0..ctor x1
        // Async call: Sekai.PostStoreAccountInheritAPIResult..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 6, 2800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private string GetPlatformButtonTextKey()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B3:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;

    B4:
        if (w8 != 0) goto B13;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        UserDataManager.IsPlatformLinked(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B11:
        if ((w0 & (1UL << 0)) == 0) goto B22;
        return Result();

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B15:
        if (w8 == 0) goto B25;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B21:
        return Result();

    B22:
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B27:
        UnresolvedCall();
    }

    private void GetRestrictInfo(Action onFinished)
    {
        // Generated implementations: 1, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<UserRestrictInfo>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;

    B10:
        UnresolvedCall();
        CallConstructor<GetRestrictInfoAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B7;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private string GetSignInCancelMessageKey(StoreAccountLinkagePlatformType platformType)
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
        // cmp w19, #1
        if (ArmCondition.EQ) goto B5;
        if (w19 != 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private UniTask<PostStoreAccountInheritAPIResult> GetStoreLinkageAccount(string idToken, StoreAccountLinkagePlatformType platformType)
    {
        // Async MoveNext: 1488 bytes, 66 blocks, 22 conditional branches.
        // Async call: CP.API.APIUtility.SetErrorHandlingMessageChangeHandler x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.InheritTopDialog.CreatePostStoreAccountInheritAPI x1
        // Async call: Sekai.InheritTopDialog.<>c__DisplayClass53_0..ctor x1
        // Async call: Sekai.PostStoreAccountInheritAPIResult..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 6, 2056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private string GetStoreLinkageOverwriteMessageKey(StoreAccountLinkagePlatformType platformType)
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
        // cmp w19, #1
        if (ArmCondition.EQ) goto B5;
        if (w19 != 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private void InheritPlatform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<PostPlatformInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B4:
        UnresolvedCall();
    }

    private bool IsAccountLinkedView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UserDataManager.IsPlatformLinked);

    B6:
        UnresolvedCall();
    }

    private bool IsLinkedStoreAccount(UserPlatformAccountLinkageModel.ProviderType providerType)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<InheritTopDialog.<>c__DisplayClass70_0>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void LinkPlatform()
    {
        // Generated implementations: 1, 188 bytes total.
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
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Sekai.InheritConfirmDialog.UnregisterSetup);

    B13:
        UnresolvedCall();
        CallConstructor<GetPlatformGamedataAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B11:
        UnresolvedCall();
    }

    private void LoginPlatformAccount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;
        if (w8 != 0) goto B6;
        TailCall(Sekai.InheritTopDialog.ShowPlatformLoginAnnounce);

    B21:
        TailCall(Sekai.InheritTopDialog.LoginPlatformAccountAndroid);

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private void LoginPlatformAccountAndroid()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.DisableTapScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Sekai.SocialManager.Login);

    B9:
        UnresolvedCall();
    }

    public void OnClickInheritIdPass()
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.InheritTopDialog.GetRestrictInfo);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.InheritIPassExecuteDialog.Setup);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void OnClickInheritPlatform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = CP.SocialController.IsLoginCompleted;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        TailCall(Sekai.InheritTopDialog.ExecutePlatformAccountInherit);

    B6:
        TailCall(Sekai.InheritTopDialog.LoginPlatformAccount);

    B7:
        UnresolvedCall();
    }

    private void OnClickInheritStoreApple()
    {
        // Generated implementations: 1, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.InheritTopDialog.SignInPlatformAccount);

    B4:
        UnresolvedCall();
    }

    private void OnClickInheritStoreGoogle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B26;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B6:
        ScreenManager.DisableTapScreen(/* … */);
        if (x0 == 0) goto B26;
        PlatformAuth.AccountAuthenticator.SignOut(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 == 0) goto B21;
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B11:
        if (w8 == 0) goto B24;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.EnableTapScreen(/* … */);

    B21:
        TailCall(Sekai.InheritTopDialog.SignInGoogleAccount);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        UnresolvedCall();
    }

    private void OnClickUnlinkStoreApple()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DeleteAppleAccountLinkageAPI>(/* … */);
        TailCall(Sekai.InheritTopDialog.ShowConfirmUnlinkStoreAccountDialog);
    }

    private void OnClickUnlinkStoreGoogle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DeleteGoogleAccountLinkageAPI>(/* … */);
        TailCall(Sekai.InheritTopDialog.ShowConfirmUnlinkStoreAccountDialog);
    }

    private void OnFailedPlatformAuth(StoreAccountLinkagePlatformType platformType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        InheritTopDialog.GetSignInCancelMessageKey(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private void OnFinishAccountUnlink(APICore<EmptyRequest, AccountUnLinkAPIResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnFinishApplovinInheritSuccessProgress(UserRestrictInfo userRestrictInfo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B15;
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
        if (x19 == 0) goto B11;

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 == 0) goto B18;

    B12:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;

    B13:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        System.String.Concat(/* … */);
        InheritConfirmDialog.GetWarningAppendString(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B12;

    B18:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B13;

    B11:
        UnresolvedCall();
    }

    private void OnFinishDeletePlatformAccount(APICore<EmptyRequest, UserInheritResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B10;
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnFinishInheritPlatformPlan(APICore<EmptyRequest, PlatformInheritResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        TailCall(Sekai.InheritConfirmDialog.InheritPlatformSetup);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnFinishLinkPlatformConfirm(APICore<EmptyRequest, UserGamedata> param)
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
        // cmp w8, #0
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B11;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.InheritConfirmDialog.RegisterSetup);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void ReLogin()
    {
        // Generated implementations: 2, 224 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.DisableTapScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Sekai.SocialManager.Logout);

    B9:
        UnresolvedCall();
    }

    private void RefreshView()
    {
        TailCall(Sekai.InheritTopDialog.Setup);
    }

    public void Setup(InheritTopDialog.InheritMode mode)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        // cmp w20, #1
        if (ArmCondition.NE) goto B6;
        goto B9;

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
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.EQ) goto B9;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        UserDataManager.IsPlatformLinked(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B9:

    B10:
        if (x0 == 0) goto B37;
        UI.CustomTextMesh.SetWordingText(/* … */);
        InheritTopDialog.SetupAccountAuthenticator(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        if (x20 == 0) goto B20;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x1 != 0) goto B40;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B21;

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B21:
        UnresolvedCall();
        InheritTopDialog.IsLinkedStoreAccount(/* … */);
        if (w0 == 0) goto B23;
        // cmp w8, #1

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B37;
        StoreAccountSigninButtonView.Setup(/* … */);
        InheritTopDialog.IsLinkedStoreAccount(/* … */);
        if (w0 == 0) goto B26;
        // cmp w8, #1
        goto B27;

    B26:

    B27:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B37;
        StoreAccountSigninButtonView.Setup(/* … */);
        InheritTopDialog.SetupStoreButtonDisplay(/* … */);
        InheritTopDialog.GetPlatformButtonTextKey(/* … */);
        if (x0 == 0) goto B37;
        UI.CustomTextMesh.SetWordingText(/* … */);
        InheritTopDialog.SetupButtonCallBack(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        goto B35;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        UserDataManager.IsPlatformLinked(/* … */);

    B35:
        if (x20 == 0) goto B37;
        TailCall(UnityEngine.GameObject.SetActive);

    B37:
        UnresolvedCall();
    }

    private void SetupAccountAuthenticator()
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
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B7;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B22;

    B6:
        return;

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();
        CallConstructor<PlatformAuth.IOSAppleAccountAuthenticator>(/* … */);
        UnresolvedCall();
        CallConstructor<PlatformAuth.AccountAuthenticator>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B22:
        UnresolvedCall();
        CallConstructor<PlatformAuth.IOSGoogleAccountAuthenticator>(/* … */);
        UnresolvedCall();
        CallConstructor<PlatformAuth.AccountAuthenticator>(/* … */);
        TailCall(Unresolved);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    private void SetupButtonCallBack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetupLinkedLabel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        goto B6;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.IsPlatformLinked(/* … */);

    B6:
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetupPlatformButtonText()
    {
        InheritTopDialog.GetPlatformButtonTextKey(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B2:
        UnresolvedCall();
    }

    private void SetupStoreButtonDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B21;
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.Show(/* … */);
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.SetPosition(/* … */);
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.Show(/* … */);
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.SetPosition(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.Transform.set_localPosition);

    B13:
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.Hide(/* … */);
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.Show(/* … */);
        if (x0 == 0) goto B33;
        StoreAccountSigninButtonView.SetPosition(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.Transform.set_localPosition);

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B23:
        if (w8 == 0) goto B31;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B33:
        UnresolvedCall();
    }

    private bool ShouldShowStoreSignIn(UserPlatformAccountLinkageModel.ProviderType providerType)
    {
        InheritTopDialog.IsLinkedStoreAccount(/* … */);
        if (w0 == 0) goto B2;
        // cmp w8, #1
        return Result();

    B2:
        return Result();
    }

    private void ShowConfirmUnlinkStoreAccountDialog(APICaller<EmptyRequest, AccountUnLinkAPIResponse> api)
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<InheritTopDialog.<>c__DisplayClass67_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.InheritConfirmDialog.UnregisterSetup);

    B8:
        UnresolvedCall();
    }

    private void ShowLinkageConfirmDialog(bool isLinkedStoreAccount, StoreAccountLinkagePlatformType platformType, Action onClickOK, Action onClickCancel)
    {
        // Generated implementations: 4, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<InheritTopDialog.<>c__DisplayClass62_0>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B9;
        InheritTopDialog.GetStoreLinkageOverwriteMessageKey(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.InheritConfirmDialog.RegisterSetup);

    B9:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.InheritConfirmDialog.RegisterSetup);

    B14:
        UnresolvedCall();
    }

    private void ShowPlatformLoginAnnounce(StoreAccountLinkagePlatformType platformType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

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
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.ReleaseNetworkIndicatorScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.EnableTapScreen(/* … */);
        // cmp w19, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B13:
        UnresolvedCall();
    }

    private void SignInGoogleAccount()
    {
        // Generated implementations: 1, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.InheritTopDialog.SignInPlatformAccount);

    B4:
        UnresolvedCall();
    }

    private UniTask SignInPlatformAccount(AccountAuthenticator accountAuthenticator, Action<string> onSucceeded, Action onFailed)
    {
        // Async MoveNext: 1284 bytes, 70 blocks, 27 conditional branches.
        // Async call: Sekai.InheritTopDialog.<>c__DisplayClass48_0..ctor x1
        // Async call: Sekai.PlatformAuth.AccountAuthenticator.SignInAccountAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SignInPlatformAccount(AccountAuthenticator accountAuthenticator, Action<string> platformLinkageProcess, StoreAccountLinkagePlatformType platformType)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.InheritTopDialog.GetRestrictInfo);

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        InheritTopDialog.SignInPlatformAccount(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private void UpdateUserData(long userId, string credential)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UserAccountManager.Create(/* … */);
        StampMissionSelectCardLocalCacheData.Delete(/* … */);
        StampMissionRuleSlideLocalCacheData.Delete(/* … */);
        UserMvDeckData.Delete(/* … */);
        StampViewLocalSetting.Delete(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserAccountManager.Load);

    B5:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 8.
}
