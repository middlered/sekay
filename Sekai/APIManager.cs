// Sekai.APIManager
namespace Sekai;

class APIManager
{
    static APIManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        TailCall(Unresolved);
    }

    public APIManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public string CallAPI<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive, APIExecuteBehaviourParam executeBehaviourParam, Dictionary<string, string> optionalHeader)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = EnvironmentConfig.ApiUrlBase;
        System.String.Concat(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B9;
        goto B10;

    B9:
        UnresolvedCall();

    B10:
        CallConstructor<APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B22;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICompleted(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPIPrepareReponse(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        APIManager.RegisterExecuteAPI<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LO) goto B20;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B20:
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public string CallAPIFirst<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive, APIExecuteBehaviourParam executeBehaviourParam, Dictionary<string, string> optionalHeader)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = EnvironmentConfig.ApiUrlBase;
        System.String.Concat(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B9;
        goto B10;

    B9:
        UnresolvedCall();

    B10:
        CallConstructor<APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B22;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICompleted(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPIPrepareReponse(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        APIManager.RegisterExecuteAPIFirst<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LO) goto B20;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B20:
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    public string CallAPIFull<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive, APIExecuteBehaviourParam executeBehaviourParam, APICore<A, B>.OnAPIEventHandler onAPIPreProcess, Dictionary<string, string> headers)
    {
        if (x25 != 0) goto B3;
        UnresolvedCall();
        if (x25 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B7;
        goto B8;

    B7:
        UnresolvedCall();

    B8:
        CallConstructor<APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B20;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICompleted(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPIPrepareReponse(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPIPreProcess(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        APIManager.RegisterExecuteAPI<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LO) goto B18;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B21;
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void CallRetry<A, B>(APICore<A, B> core)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B18;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ResetStatus(/* … */);
        APIManager.RegisterExecuteAPIFirst<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LO) goto B17;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B17;

    B15:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B31;

    B20:
        UnresolvedCall();
        goto B31;

    B21:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string CallStubAPI<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Application.streamingAssetsPath;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B9;
        goto B10;

    B9:
        UnresolvedCall();

    B10:
        CallConstructor<APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICompleted(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPIPrepareReponse(/* … */);
        if (x8 != 0) goto B19;
        UnresolvedCall();

    B19:
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SendStubRequest(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B23;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public string CallStubAPIFullPath<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Application.streamingAssetsPath;
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B9;
        goto B10;

    B9:
        UnresolvedCall();

    B10:
        CallConstructor<APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICallBackReponse(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPICompleted(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.add_OnAPIPrepareReponse(/* … */);
        if (x8 != 0) goto B19;
        UnresolvedCall();

    B19:
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SendStubRequest(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B23;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public static FastAESCrypt CreateCrypt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<CP.FastAESCrypt>(/* … */);
        return Result();
    }

    private void DequeueSerialExecuteAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x20 == 0) goto B8;
        APICoreParam.NotifyRequestStart(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void EnqueueSerialExecuteAPI(APICoreParam core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        APIManager.IsExecutingSerialAPI(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.APIManager.DequeueSerialExecuteAPI);

    B6:
        UnresolvedCall();
    }

    private void EnqueueSerialExecuteAPIFirst(APICoreParam core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        APIManager.IsExecutingSerialAPI(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.APIManager.DequeueSerialExecuteAPI);

    B6:
        UnresolvedCall();
    }

    public APICoreParam GetExecutingAPI(string apiId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsAnyAPIExecuting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B13:
        if (w8 == 0) goto B18;

    B14:
        if (x8 == 0) goto B9;

    B15:
        // cmp w8, #0
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B18:
        UnresolvedCall();
        if (x8 != 0) goto B15;

    B9:
        UnresolvedCall();
    }

    public bool IsExecutingAPI(string apiId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        if (w8 == 0) goto B16;
        TailCall(Sekai.CaptchaCoordinator.IsWaiting);

    B16:
        UnresolvedCall();
        TailCall(Sekai.CaptchaCoordinator.IsWaiting);

    B4:
        UnresolvedCall();
    }

    public bool IsExecutingSerialAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
        goto B13;

    B13:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsExecutingSerialAPI(string ignoreApiId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #5
        if (ArmCondition.NE) goto B5;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B24;
        goto B16;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnAPICallBackReponse<A, B>(APICore<A, B> core)
    {
        return;
    }

    private void OnAPICompleted<A, B>(APICore<A, B> core)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = APICoreParam.IsRequireTokenAPI;
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B15;
        CaptchaCoordinator.IsWaiting(/* … */);
        if (w0 == 0) goto B16;

    B14:
        goto B5;

    B15:
        UnresolvedCall();
        CaptchaCoordinator.IsWaiting(/* … */);
        if (w0 != 0) goto B14;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        APIManager.DequeueSerialExecuteAPI(/* … */);

    B5:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnAPIPrepareReponse<A, B>(APICore<A, B> core)
    {
        return;
    }

    protected override void OnInitialize()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<CP.FastAESCrypt>(/* … */);
        TailCall(Unresolved);
    }

    private void RegisterExecuteAPI<A, B>(APICore<A, B> core)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = APICoreParam.IsRequireTokenAPI;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SendRequest(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B5;
        TailCall(Sekai.APIManager.EnqueueSerialExecuteAPI);

    B5:
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    private void RegisterExecuteAPIFirst<A, B>(APICore<A, B> core)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        _ = APICoreParam.IsRequireTokenAPI;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SendRequest(/* … */);
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B5;
        TailCall(Sekai.APIManager.EnqueueSerialExecuteAPIFirst);

    B5:
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    private void RegisterStubExecuteAPI<A, B>(APICore<A, B> core)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.SendStubRequest(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    public void ResumeSerialQueue()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.APIManager.DequeueSerialExecuteAPI);

    B2:
        return;
    }

    public UniTask WaitAllAPIFinished(float timeout = 10)
    {
        // Async MoveNext: 712 bytes, 39 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.APIManager.get_ExecuteAPICount x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitFinishAllAPI(float timeout = 10)
    {
        // Generated implementations: 6, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitFinishSerialAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public IEnumerator WaitFinishSerialAPI(string ignoreApiId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public FastAESCrypt get_Crypt()
    {
        return Result();
    }

    public int get_ExecuteAPICount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B11:
        if (w8 == 0) goto B16;

    B12:
        if (x8 == 0) goto B4;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        if (x8 != 0) goto B13;

    B4:
        UnresolvedCall();
    }

    public int get_ExecuteSerialAPICount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsSerialQueueHeld()
    {
        return Result();
    }

    public string get_SessionToken()
    {
        return Result();
    }

    public void set_SessionToken(string value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 12.
}
