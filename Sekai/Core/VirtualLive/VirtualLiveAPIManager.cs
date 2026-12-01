// Sekai.Core.VirtualLive.VirtualLiveAPIManager
namespace Sekai.Core.VirtualLive;

class VirtualLiveAPIManager
{
    public VirtualLiveAPIManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ExecuteArchiveCheerMessageAPI(VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)
    {
        // Generated implementations: 1, 60 bytes total.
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
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VirtualLiveAPIManager.TryCreateCheerMessageUsage(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        if (x1 != 0) goto B6;
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B6:
        if (x21 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (x23 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B9:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        PutUserArchiveVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        goto B26;

    B24:
        if (x8 == 0) goto B26;
        CallIndirect(x9);

    B26:
        return;

    B27:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ExecuteArchiveCheerPointAPI(bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B8:
        if (w8 != 0) goto B15;
        goto B24;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w21, #0x12
        if (w8 == 0) goto B24;

    B15:
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        Core.VirtualLive.CheerActionStack.Clear(/* … */);

    B24:
        if (x0 == 0) goto B27;
        PutUserArchiveVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public void ExecuteArchiveFinishAPI(Action onFinished)
    {
        // Generated implementations: 1, 32 bytes total.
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
        if (x20 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x22 != 0) goto B14;
        goto B27;

    B13:
        UnresolvedCall();
        if (x22 == 0) goto B27;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B20;

    B19:

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        PutUserArchiveVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B27;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        if (x19 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public void ExecuteArchiveStartAPI(Action onFinished, Action onFailed)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserArchiveVirtualLiveScheduleAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void ExecuteCheerMessageAPI(VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B57;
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

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VirtualLiveAPIManager.TryCreateCheerMessageUsage(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        if (x1 != 0) goto B6;
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B6:
        if (x21 == 0) goto B71;
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        Core.VirtualLive.VirtualLiveLogManager.GetCheerPointAction(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        UnresolvedCall();
        if (x0 == 0) goto B71;
        CallIndirect(x9);
        if (x0 == 0) goto B71;
        if (x9 == 0) goto B48;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B48:
        UnresolvedCall();
        goto B49;

    B63:
        if (x8 == 0) goto B70;
        CallIndirect(x9);
        goto B70;

    B18:

    B49:
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B71;
        CallIndirect(x9);
        if (x0 == 0) goto B71;
        if (x9 == 0) goto B51;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B51:
        UnresolvedCall();
        goto B66;

    B26:

    B66:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B71;
        if (x23 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B45;

    B29:
        if (w8 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B53;
        goto B71;

    B37:
        UnresolvedCall();
        if (x0 == 0) goto B71;

    B53:
        PutUserVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B71;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        if (x19 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x0 == 0) goto B71;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);

    B70:
        return;

    B71:
        UnresolvedCall();

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ExecuteCheerPointAPI(int privateCount, bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B76;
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

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B8:
        if (w8 != 0) goto B15;
        goto B67;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        // cmp w22, #0x12
        if (w8 == 0) goto B67;

    B15:
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        Core.VirtualLive.VirtualLiveLogManager.GetAction(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B75;
        CallIndirect(x9);
        if (x0 == 0) goto B75;
        if (x9 == 0) goto B81;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B29;

    B81:
        UnresolvedCall();
        CallIndirect(x9);
        if (x21 != 0) goto B34;
        goto B75;

    B82:
        CallIndirect(x9);
        if (x21 == 0) goto B75;

    B34:
        UnresolvedCall();
        if (x0 == 0) goto B75;
        CallIndirect(x9);
        if (x0 == 0) goto B75;
        if (x9 == 0) goto B84;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B84:
        UnresolvedCall();
        goto B85;

    B41:

    B85:
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B75;
        UnresolvedCall();
        if (x22 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 != 0) goto B52;
        goto B75;

    B51:
        if (x21 == 0) goto B75;

    B52:
        UnresolvedCall();
        if (x8 == 0) goto B75;
        // cmp w20, #1
        Core.VirtualLive.VirtualLiveAPIManager.IsRequestModified(/* … */);
        if (w0 == 0) goto B74;
        if (x0 == 0) goto B75;
        Core.VirtualLive.CheerActionStack.Clear(/* … */);
        if (x8 == 0) goto B75;
        if (x20 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VirtualLiveLogManager.Setting>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        UserVirtualLiveUpdateRequest.DeepCopy(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B75;
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        Core.VirtualLive.VirtualLiveLogManager.GetAction(/* … */);
        if (x20 == 0) goto B75;
        UnresolvedCall();

    B67:
        if (x0 == 0) goto B75;
        PutUserVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B75;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        if (x19 == 0) goto B75;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x0 == 0) goto B75;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);

    B74:
        return;

    B75:
        UnresolvedCall();
    }

    public void ExecuteExitLogAPI()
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
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (x21 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B11;
        goto B33;

    B10:
        UnresolvedCall();
        if (x21 == 0) goto B33;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B29;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B33;
        PutUserVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B33;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        if (x19 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B31:
        UnresolvedCall();
        if (x8 != 0) goto B17;
        goto B16;

    B33:
        UnresolvedCall();
    }

    public void ExecuteFinishAPI(int privateCount, Action onFinished)
    {
        // Generated implementations: 1, 32 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        Core.VirtualLive.VirtualLiveLogManager.GetAction(/* … */);
        if (x22 == 0) goto B34;
        UnresolvedCall();
        if (x23 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 != 0) goto B18;
        goto B34;

    B17:
        if (x22 == 0) goto B34;

    B18:
        UnresolvedCall();
        if (x23 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 != 0) goto B26;
        goto B34;

    B25:
        if (x22 == 0) goto B34;

    B26:
        UnresolvedCall();
        if (x1 == 0) goto B34;
        // cmp w20, #1
        if (x0 == 0) goto B34;
        PutUserVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B34;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        if (x19 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B34;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public void ExecutePaidCheerMessageAPI(VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VirtualLiveAPIManager.TryCreateCheerMessageUsage(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        if (x1 != 0) goto B6;
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B6:
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveArchivePlaySeconds(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveChapterFromSeconds(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B38;
        if (x23 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B15:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B38;
        PutUserPaidVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B38;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        goto B37;

    B35:
        if (x8 == 0) goto B37;
        CallIndirect(x9);

    B37:
        return;

    B38:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ExecutePaidCheerPointAPI(bool isForce = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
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

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B8:
        if (w8 != 0) goto B15;
        goto B30;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        // cmp w21, #0x12
        if (w8 == 0) goto B30;

    B15:
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveArchivePlaySeconds(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveChapterFromSeconds(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B33;

    B28:
        if (x0 == 0) goto B33;
        Core.VirtualLive.CheerActionStack.Clear(/* … */);

    B30:
        if (x0 == 0) goto B33;
        PutUserPaidVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B33;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    public void ExecutePaidFinishAPI(Action onFinished)
    {
        // Generated implementations: 1, 32 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserVirtualLiveUpdateRequest>(/* … */);
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (x22 != 0) goto B14;
        goto B33;

    B13:
        UnresolvedCall();
        if (x22 == 0) goto B33;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B35;

    B19:

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveArchivePlaySeconds(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveChapterFromSeconds(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B26:
        if (x0 == 0) goto B33;
        PutUserPaidVirtualLiveScheduleAPI.Setup(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B33;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        CP.API.APIUtility.SetErrorHandlingMessageChangeHandler(/* … */);
        if (x19 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B33:
        UnresolvedCall();
    }

    public void ExecutePaidStartAPI(Action onFinished)
    {
        // Generated implementations: 1, 72 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveArchivePlaySeconds(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveChapterFromSeconds(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B17;

    B9:

    B17:
        UnresolvedCall();
        CallConstructor<PostUserPaidVirtualLiveScheduleAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B12;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void ExecuteStartAPI(string roomName, Action onFinished, Action onError)
    {
        // Generated implementations: 1, 72 bytes total.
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
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserVirtualLiveScheduleRequest>(/* … */);
        if (x23 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserVirtualLiveScheduleAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private bool IsRequestModified()
    {
        if (x9 == 0) goto B35;
        if (x11 == 0) goto B42;
        if (x10 == 0) goto B35;
        if (x12 == 0) goto B34;
        // cmp w8, w13
        if (ArmCondition.NE) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;

    B7:
        if (x13 == 0) goto B35;
        if (x14 == 0) goto B35;
        // cmp w13, w14
        if (ArmCondition.NE) goto B34;
        if (ArmCondition.NE) goto B7;
        goto B44;

    B42:
        if (x10 == 0) goto B35;
        if (x8 != 0) goto B34;

    B44:
        if (x8 == 0) goto B19;
        if (x1 == 0) goto B34;
        CallIndirect(x10);
        if (w0 == 0) goto B34;
        if (x9 != 0) goto B47;
        goto B35;

    B19:
        if (x1 != 0) goto B34;

    B47:
        if (x8 == 0) goto B52;
        if (x10 == 0) goto B35;
        if (x1 == 0) goto B34;
        CallIndirect(x10);
        if (w0 == 0) goto B34;
        if (x9 != 0) goto B54;
        goto B35;

    B52:
        if (x10 == 0) goto B35;
        if (x8 != 0) goto B34;

    B54:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UserVirtualLiveAction.Equals(/* … */);
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        // cmp w8, w9
        return Result();

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    private void OnFinishArchiveStartAPI(APICore<EmptyRequest, SuiteUserCommonResponse> core, Action onFinished, Action onFailed)
    {
        if (x1 == 0) goto B10;
        if (x2 == 0) goto B4;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B4;
        CallIndirect(x8);

    B4:
        // cmp w8, #0x11
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        if (x19 == 0) goto B9;
        // cmp w8, #0xd
        if (ArmCondition.NE) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnFinishCheerMessageAPI(APICore<UserVirtualLiveUpdateRequest, UserVirtualLiveUpdateResponse> core, VirtualLiveCurrencyType currencyType, int messageId, int quantity, Action onSuccess, Action onFailed, string requestId)
    {
        // Async MoveNext: 1476 bytes, 88 blocks, 34 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: Sekai.VirtualLiveUtility.ShowAPIRetryDialog<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishCheerPointAPI(APICore<UserVirtualLiveUpdateRequest, UserVirtualLiveUpdateResponse> core)
    {
        // Async MoveNext: 1228 bytes, 74 blocks, 30 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 1240 bytes total.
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

    private void OnFinishLiveAPI(APICore<UserVirtualLiveUpdateRequest, UserVirtualLiveUpdateResponse> core, Action onFinished)
    {
        // Async MoveNext: 2060 bytes, 140 blocks, 52 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Core.VirtualLive.VirtualLiveLogManager.Setting..ctor x1
        // Async call: Sekai.LiveTransitioner.Destroy x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: Sekai.VirtualLiveRewardData..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishPaidStartAPI(APICore<PostUserPaidVirtualLiveScheduleRequest, SuiteUserCommonResponse> core, Action onFinished)
    {
        if (x1 == 0) goto B9;
        if (x2 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnFinishStartAPI(APICore<PostUserVirtualLiveScheduleRequest, SuiteUserCommonResponse> core, Action onFinished)
    {
        if (x1 == 0) goto B9;
        if (x2 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, int virtualLiveId, int scheduleId, Nullable<int> virtualLivePart)
    {
        // Generated implementations: 1, 284 bytes total.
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
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.CheerActionStack>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserArchiveVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserArchiveVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserArchiveVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterPaidVirtualLives(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterPaidVirtualLives(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<PutUserPaidVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserPaidVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PutUserPaidVirtualLiveScheduleAPI>(/* … */);
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        UserVirtualLiveUpdateRequest.DeepCopy(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private bool TryCreateCheerMessageUsage(VirtualLiveCurrencyType currencyType, int messageId, int quantity, out UsedVirtualItemOrCheerMessage usedVirtualItemOrCheerMessage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        Core.VirtualLive.VirtualLiveController.TryGetConsumedResourceType(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UsedVirtualItemOrCheerMessage>(/* … */);
        if (x23 == 0) goto B12;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        // cmp w22, #3
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.ResourceId;

    B9:
        goto B11;

    B10:

    B11:
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    public CheerActionStack get_CheerActionStack()
    {
        return Result();
    }

    public bool get_IsWaitingCallback()
    {
        return Result();
    }

    public LoadingTimeStack get_LoadingTimeStack()
    {
        return Result();
    }

    public MusicPlayStack get_MusicPlayStack()
    {
        return Result();
    }

    public Action get_OnAPIInterruption()
    {
        return Result();
    }

    public Action<UserVirtualLiveUpdateResponse> get_OnUpdateCheerPoint()
    {
        return Result();
    }

    private void set_CheerActionStack(CheerActionStack value)
    {
        TailCall(Unresolved);
    }

    private void set_IsWaitingCallback(bool value)
    {
        return;
    }

    private void set_LoadingTimeStack(LoadingTimeStack value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicPlayStack(MusicPlayStack value)
    {
        TailCall(Unresolved);
    }

    public void set_OnAPIInterruption(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateCheerPoint(Action<UserVirtualLiveUpdateResponse> value)
    {
        TailCall(Unresolved);
    }

}
