// Sekai.AdRewardManager
namespace Sekai;

class AdRewardManager
{
    public AdRewardManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public bool CheckDailyLimit(MasterAdReward masterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetUserAdReward(/* … */);
        if (w9 == 0) goto B8;
        if (x0 == 0) goto B8;
        UserAdReward.IsDateChange(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B8:
        // cmp w8, #0
        return Result();

    B9:
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool CheckDailyLimit(string adRewardPlayType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterAdReward(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetUserAdReward(/* … */);
        // cmp w8, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B11;

    B9:
        // cmp w8, #0
        return Result();

    B10:
        // cmp w8, #0
        return Result();

    B11:
        UserAdReward.IsDateChange(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    public void CompleteDisplayAd(AppLovinManager.AppLovinAdState result)
    {
        // Generated implementations: 2, 200 bytes total.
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

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B19;
        if (w20 != 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B39;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;

    B8:
        if (w8 == 0) goto B42;

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;
        goto B25;

    B11:
        // cmn w21, #1
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B56;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;
        TailCall(Sekai.APICoreParam.set_ModuleMaintenanceType);

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if (w8 == 0) goto B44;

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B45;

    B22:
        if (w8 == 0) goto B47;

    B23:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B56;

    B25:
        ScreenManager.Show1ButtonDialog<object>(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B52;
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B29:
        if (w8 == 0) goto B54;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if (w8 == 0) goto B49;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;
        goto B50;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B40:
        if (x0 == 0) goto B56;
        AdLoadingIndicator.Hide(/* … */);
        if (w8 != 0) goto B9;

    B42:
        UnresolvedCall();
        goto B9;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B45:
        if (x0 == 0) goto B56;
        AdLoadingIndicator.Hide(/* … */);
        if (w8 != 0) goto B23;

    B47:
        UnresolvedCall();
        goto B23;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B50:
        if (x0 == 0) goto B56;
        AdLoadingIndicator.Hide(/* … */);
        return;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B56:
        UnresolvedCall();
    }

    private void DisableUIOperation()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.AdLoadingIndicator.Show);

    B16:
        UnresolvedCall();
    }

    public void DisplayAd(string adRewardPlayType, Action<AdRewardManager.AdRewardState, UserResource[]> callback, Nullable<int> gameCharacterId, int shopItemId = -1)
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
        if (w8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x0 == 0) goto B12;
        if (x20 == 0) goto B13;
        System.String.Equals(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Dialog.AdRewardConfirmDialog.Setup);

    B12:
        TailCall(Sekai.AdRewardManager.DisplayExpired);

    B13:
        UnresolvedCall();
    }

    public void DisplayExpired()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private void EnableUIOperation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.AdLoadingIndicator.Hide);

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

    public int GetDailyCount(MasterAdReward masterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.GetUserAdReward(/* … */);
        if (w0 == 0) goto B10;
        if (x20 == 0) goto B8;
        UserAdReward.IsDateChange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public int GetDailyCount(string adRewardPlayType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterAdReward(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        UserDataManager.GetUserAdReward(/* … */);
        if (w0 == 0) goto B13;
        if (x20 == 0) goto B11;
        UserAdReward.IsDateChange(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B11:
        return Result();

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool IsEnableEventCheck(string rewardType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        EventUtility.GetMasterEventInSession(/* … */);
        TailCall(Sekai.EventUtility.IsPlayableEvent);

    B4:
        return Result();
    }

    public static bool IsExistsAdReward()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B21;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B9;

    B8:
        // cmp x22, x8
        if (ArmCondition.GE) goto B19;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterAdReward(/* … */);
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        AdRewardManager.CheckDailyLimit(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B18;
        EventUtility.GetMasterEventInSession(/* … */);
        EventUtility.IsPlayableEvent(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B18:
        goto B20;

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private void LoadRewardedAd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AdRewardManager.DisableUIOperation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(AppLovinManager.LoadAd);

    B4:
        UnresolvedCall();
    }

    private void OnClickDisplayAd()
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
        AdRewardManager.DisableUIOperation(/* … */);
        UnresolvedCall();
        CallConstructor<PostUserAdRewardAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        if (x20 == 0) goto B5;
        APICoreParam.set_ErrorHandlingMessageChange(/* … */);
        TailCall(Sekai.APICoreParam.set_ModuleMaintenanceType);

    B5:
        UnresolvedCall();
    }

    private void OnFailedAdLoad()
    {
        // Generated implementations: 2, 344 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B14;
        AdLoadingIndicator.Hide(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFinishedPostUserAdRewardGLAPI(APICore<PostUserAdRewardAPIRequest, UserAdRewardReceiveResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(AppLovinManager.LoadAd);

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B9:
        if (x0 == 0) goto B14;
        TailCall(Sekai.AdLoadingIndicator.Hide);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFinishedPutUserAdRewardGLAPI(APICore<PutUserAdRewardAPIRequest, PutUserAdRewardResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B16;
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();

    B7:
        CP.SystemUtility.SafeCallback(/* … */);

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B11:
        return;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B14:
        if (x0 == 0) goto B16;
        AdLoadingIndicator.Hide(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        TailCall(Sekai.AdLoadingIndicator.Hide);

    B11:
        UnresolvedCall();
    }

    public void OnInterruption()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        UnresolvedCall();

    B2:
        return;
    }

    private void OnRetryPostUserAdRewardAPI()
    {
        TailCall(Sekai.AdRewardManager.DisableUIOperation);
    }

    private void OnRetryPutUserAdRewardAPI()
    {
        TailCall(Sekai.AdRewardManager.DisableUIOperation);
    }

    private void OnSucceededAdLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(AppLovinManager.ShowRewardedAd);

    B4:
        UnresolvedCall();
    }

    private void OnUserCancelled()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        UnresolvedCall();

    B2:
        return;
    }

    private APIErrorHandleActionAssign PostUserAdRewardGLAPIErrorHandler(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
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
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w8, #0x190
        if (ArmCondition.NE) goto B11;
        if (x19 == 0) goto B25;
        if (x8 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B20;

    B11:
        return Result();

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B20;

    B16:
        System.String.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        WordingManager.Get(/* … */);
        UnresolvedCall();

    B21:
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        goto B21;

    B25:
        UnresolvedCall();
    }

    public void Reinitialize()
    {
        return;
    }

    public void add_OnCompleted(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void executeCallback(AdRewardManager.AdRewardState result, UserResource[] obtainedRewards)
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        return;

    B4:
        CP.SystemUtility.SafeCallback(/* … */);
        return;
    }

    public void remove_OnCompleted(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

}
