// Sekai.UserAccountManager
namespace Sekai;

class UserAccountManager
{
    public UserAccountManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void Authentication(Action<bool, bool, string, UserBanInfo, string[]> onFinished, bool receiveUserData, AuthTriggerType authTriggerType, bool firstExecute = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        if (x9 == 0) goto B12;
        if (x9 == 0) goto B5;
        goto B17;

    B5:

    B17:
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserAuthAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B9;
        if (x21 == 0) goto B12;
        APIExecutor.ExecuteFirst<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B11;

    B9:
        if (x21 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void AuthenticationIgnoreRuleAgreement(Action<bool, bool, string, UserBanInfo, string[]> onFinished, bool receiveUserData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x9 == 0) goto B8;
        if (x9 == 0) goto B5;
        goto B12;

    B5:

    B12:
        UnresolvedCall();
        CallConstructor<PutUserAuthIgnoreRuleAgreementAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B8:
        UnresolvedCall();
    }

    public void ClearSignedCookieCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.PlayerPrefs.DeleteKey(/* … */);
        UnityEngine.PlayerPrefs.DeleteKey(/* … */);
        TailCall(UnityEngine.PlayerPrefs.Save);
    }

    public bool Create(UserRegistration apiResponse, string credential)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        UserAccountManager.Save(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        goto B18;

    B8:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool Create(long userId, string credential)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UserAccountManager.Save(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        goto B15;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Delete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.PlayerPrefs.DeleteKey(/* … */);
        UnityEngine.PlayerPrefs.DeleteKey(/* … */);
        UnityEngine.PlayerPrefs.Save(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AccountDeviceIdData.Delete(/* … */);
        UserMvDeckData.Delete(/* … */);
        StampViewLocalSetting.Delete(/* … */);
        UserAccountManager.Load(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogException);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DumpDeviceInfo()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.SystemInfo.deviceName;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.deviceModel;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.operatingSystem;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.deviceType;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.graphicsDeviceName;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.processorType;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.processorCount;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.processorFrequency;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.systemMemorySize;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.Screen.currentResolution;
        _ = UnityEngine.Resolution.width;
        UnresolvedCall();
        _ = UnityEngine.Resolution.height;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.Resolution.refreshRate;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.batteryLevel;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        _ = UnityEngine.SystemInfo.batteryStatus;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        return;
    }

    private APIErrorHandleActionAssign ErrorHandledAuthentication(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        // Generated implementations: 5, 1472 bytes total.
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

    B2:
        if (x20 == 0) goto B45;
        if (x8 == 0) goto B45;
        // cmp w8, #0x194
        if (ArmCondition.GT) goto B50;
        // cmp w8, #0x193
        if (ArmCondition.EQ) goto B55;
        // cmp w8, #0x194
        if (ArmCondition.NE) goto B44;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x23 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B45;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B62;

    B50:
        // cmp w8, #0x195
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #0x1aa
        if (ArmCondition.NE) goto B44;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B45;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B61;

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B32;
        if (x21 == 0) goto B33;

    B12:
        if (x19 != 0) goto B36;
        goto B45;

    B24:
        UnresolvedCall();
        CallConstructor<GetUserInheritLimitEventEndAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (w8 == 0) goto B37;
        if (x21 == 0) goto B38;

    B26:
        if (x20 != 0) goto B41;
        goto B45;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B45;

    B36:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        goto B61;

    B37:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B45;

    B41:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B61:

    B62:
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);

    B44:
        return Result();

    B45:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign ErrorHandledRegisterUser(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #0x1ad
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B8:
        TailCall(Sekai.UserAccountManager.ErrorHandledAuthentication);

    B9:
        UnresolvedCall();
    }

    public void ExecuteGetUserGameData(Action<bool> onFinished)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<GetUserGameDataAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private UniTask ExecuteIntegrityAPI()
    {
        // Async MoveNext: 1836 bytes, 103 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: PlayIntegrityService..ctor x1
        // Async call: PlayIntegrityService.GetIntegrityAPITokenAsync x1
        // Async call: Sekai.ACLocalCacheData.LoadFromStorage x1
        // Async call: Sekai.ACLocalCacheData.SaveToStorage x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Generated implementations: 2, 1848 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private float GetFloat(string key)
    {
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B2;
        TailCall(UnityEngine.PlayerPrefs.GetFloat);

    B2:
        return Result();
    }

    private int GetInt(string key)
    {
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B2;
        TailCall(UnityEngine.PlayerPrefs.GetInt);

    B2:
        return Result();
    }

    public string GetSignedCookieCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        UnityEngine.PlayerPrefs.GetString(/* … */);
        System.Int64.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = System.DateTime.Now;
        if (w9 == 0) goto B16;
        TimeUtility.DateTimeToTimestamp(/* … */);
        // cmp x0, x8
        if (ArmCondition.GT) goto B10;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        TimeUtility.DateTimeToTimestamp(/* … */);
        // cmp x0, x8
        if (ArmCondition.LE) goto B15;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnityEngine.PlayerPrefs.DeleteKey(/* … */);
        UnityEngine.PlayerPrefs.DeleteKey(/* … */);
        UnityEngine.PlayerPrefs.Save(/* … */);

    B17:
        return Result();
    }

    public void GetSignedCookieSigunature(Action<bool> onFinished, bool showErrorDialog = true)
    {
        // Generated implementations: 3, 824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UserAccountManager.GetSignedCookieCache(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        UnresolvedCall();
        CallConstructor<PostSignedCookieAuthAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B9;
        // cmp w8, #0
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        return;

    B9:
        UnresolvedCall();
    }

    private string GetString(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B4;
        TailCall(UnityEngine.PlayerPrefs.GetString);

    B4:
        return Result();
    }

    private long GetStringToLong(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B5;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        System.Int64.TryParse(/* … */);

    B7:
        return Result();
    }

    private ulong GetStringToULong(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B5;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        System.UInt64.TryParse(/* … */);

    B7:
        return Result();
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B42;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        goto B9;

    B42:

    B9:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B43;

    B11:
        System.Int64.TryParse(/* … */);

    B43:
        if (x24 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B44;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        goto B18;

    B44:

    B18:
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AccountDeviceIdData.LoadFromStorage(/* … */);
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
        goto B33;

    B23:
        UnresolvedCall();
        goto B33;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogException(/* … */);
        return;

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void LoadOrCreateGudids()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.KeychainPlugin.KeychainGetValue(/* … */);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        System.Guid.NewGuid(/* … */);
        System.Guid.ToString(/* … */);
        UnresolvedCall();
        CP.KeychainPlugin.KeychainSetValue(/* … */);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = AdjustManager.Idfa;
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B6:
        if (x8 == 0) goto B22;

    B7:
        if (x8 == 0) goto B23;

    B8:
        return;

    B9:
        UnresolvedCall();
        goto B25;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);
        if (x8 != 0) goto B6;

    B21:
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B22:
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B23:
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void LoadOrCreateInstallId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.PlayerPrefs.HasKey(/* … */);
        if (w0 == 0) goto B6;
        UnityEngine.PlayerPrefs.GetString(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        System.Guid.NewGuid(/* … */);
        System.Guid.ToString(/* … */);
        UnresolvedCall();
        UnityEngine.PlayerPrefs.SetString(/* … */);

    B9:
        return;
        goto B14;
        goto B14;
        goto B14;
        goto B14;

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogException(/* … */);
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void LoginCompleted()
    {
        return;
    }

    public void Logout()
    {
        return;
    }

    private void OnFailedAuthAPI()
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishedPostUserAPI(APICore<UserAPIRequest, UserAPIResponse> apiCore)
    {
        // Generated implementations: 1, 60 bytes total.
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
        if (x20 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UserAccountManager.Create(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if (x8 == 0) goto B17;
        CallIndirect(x9);

    B9:
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        goto B9;

    B14:
        UnresolvedCall();
        goto B34;

    B15:
        UnresolvedCall();
        goto B34;

    B16:
        UnresolvedCall();
        goto B34;

    B17:
        UnresolvedCall();
        goto B34;

    B18:
        UnresolvedCall();
        goto B34;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B35;
        CallIndirect(x9);
        return;

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishedPutUserAuthAPI(APICore<UserAuthRequest, UserAuthResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x24 == 0) goto B21;
        CallIndirect(x8);

    B10:
        return;

    B11:
        if (x8 == 0) goto B16;
        // cmp w8, #0x1d
        if (ArmCondition.NE) goto B10;
        if (x8 == 0) goto B22;
        CallIndirect(x9);
        goto B10;

    B15:
        UnresolvedCall();
        goto B37;

    B16:
        UnresolvedCall();
        goto B37;

    B17:
        UnresolvedCall();
        goto B37;

    B18:
        UnresolvedCall();
        goto B37;

    B19:
        UnresolvedCall();
        goto B37;

    B20:
        UnresolvedCall();
        goto B37;

    B21:
        UnresolvedCall();
        goto B37;

    B22:
        UnresolvedCall();
        goto B37;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B38;
        CallIndirect(x9);
        return;

    B36:
        UnresolvedCall();
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        UserAccountManager.LoadOrCreateInstallId(/* … */);
        UserAccountManager.Load(/* … */);
        return;
    }

    private void OpenStore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Application.OpenURL);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Application.OpenURL);
    }

    public void RegisterUser(Action<bool> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserAPI>(/* … */);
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

    public void Save()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B5;
        System.Int64.ToString(/* … */);
        UnityEngine.PlayerPrefs.SetString(/* … */);
        if (x8 == 0) goto B10;

    B5:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B11;
        UnityEngine.PlayerPrefs.SetString(/* … */);

    B8:
        UnityEngine.PlayerPrefs.Save(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B21;

    B11:
        UnresolvedCall();
        goto B21;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SendParam()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        ACUtility.SendStatus(/* … */);

    B5:
        return;
    }

    private void SetSignedCookieCache(string cookie)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        System.DateTime.AddHours(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.DateTimeToTimestamp(/* … */);
        UnityEngine.PlayerPrefs.SetString(/* … */);
        System.Int64.ToString(/* … */);
        UnityEngine.PlayerPrefs.SetString(/* … */);
        UnityEngine.PlayerPrefs.Save(/* … */);
        return;
        goto B13;
        goto B13;
        goto B13;
        goto B13;
        goto B13;
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogException(/* … */);
        return;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateDeviceId(string newDeviceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B10;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AccountDeviceIdData.SaveToStorage(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B22;

    B11:
        UnresolvedCall();
        goto B22;
        goto B16;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogException);

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask<APICore<RuleAgreementRequest, SuiteUserCommonResponse>> UserRuleAgreementAsync(AgreementRuleType[] ruleTypes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Service.RuleAgreementService>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B4;
        TailCall(Sekai.Service.RuleAgreementService.PutUserRuleAgreementsAsync);

    B4:
        UnresolvedCall();
    }

    public UserAccountData get_Data()
    {
        return Result();
    }

    public string get_DeviceId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_Exists()
    {
        if (x8 == 0) goto B2;
        // cmp x8, #0
        return Result();

    B2:
        return Result();
    }

    public string get_Idfa()
    {
        return Result();
    }

    public string get_InstallId()
    {
        return Result();
    }

    public bool get_IsLogin()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;

    B3:
        return Result();
    }

    public bool get_IsStreamingLiveForceEnter()
    {
        return Result();
    }

    public string get_KeychainUdid()
    {
        return Result();
    }

    public string get_MacAddr()
    {
        return Result();
    }

    public string get_SignedCookieSignature()
    {
        return Result();
    }

    private void set_IsStreamingLiveForceEnter(bool value)
    {
        return;
    }

}
