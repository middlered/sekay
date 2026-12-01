// Sekai.APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai;

class APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    public APICore(string api, APICoreParam.Method method, A request)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallConstructor<APICoreParam>(/* … */);
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.UnityWebRequestClient>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    protected void CallBackReponse(ClientErrorResponse errorResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, #0x10
        if (ArmCondition.NE) goto B4;
        UnresolvedCall();
        CallConstructor<APIResult>(/* … */);
        UnresolvedCall();
        goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<APIResult>(/* … */);
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        TailJumpIndirect(x3);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected void Completed()
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public T ConvertResponse<T>(UnityWebRequestClient httpClient, bool isUnarchiveFlg = true)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        if (x25 == 0) goto B21;
        _ = CP.UnityWebRequestClient.ResponseBytes;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w24 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        CP.FastAESCrypt.DecryptBytes(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B13:
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        TailCall(Unresolved);

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        return Result();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private string GetUserExecuteLocationHeaderParam()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        // cmp w8, #8
        if (ArmCondition.NE) goto B7;
        goto B23;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        // cmp w8, #4
        if (ArmCondition.NE) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        // cmp w8, #5
        if (ArmCondition.NE) goto B21;
        goto B22;

    B20:
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.EQ) goto B22;

    B21:
        // cmp w8, #6
        if (ArmCondition.NE) goto B24;

    B22:

    B23:
        System.Enum.ToString(/* … */);
        return Result();

    B24:
        return Result();

    B14:
        UnresolvedCall();
    }

    public void NotifyCaptchaFailure()
    {
        if (x0 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B6:
        TailCall(Sekai.APICore<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CallBackReponse);

    B7:
        UnresolvedCall();
    }

    public void OverwriteResponse(string url, B response, APIState resultState, HttpResult.Status httpState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<APIResult>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.UnityWebRequestClient>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CP.UnityWebRequestClient.Get(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        CP.HttpResult.SetStatus(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected void PrepareReponse()
    {
        UnresolvedCall();
        if (x8 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void ResetStatus()
    {
        if (x0 == 0) goto B5;
        TailCall(CP.UnityWebRequestClient.Reset);

    B5:
        UnresolvedCall();
    }

    public IEnumerator SendRequest(MonoBehaviour parentObj, bool isUnarchive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<APICore.<SendRequest>d__35<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public IEnumerator SendStubRequest(MonoBehaviour parentObj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<APICore.<SendStubRequest>d__37<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void SetCertificateHandler(CertificateHandler certificateHandler)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool TryHandleCaptcha()
    {
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B2;
        APIExecutor.TryHandleCaptcha<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B2:
        UnresolvedCall();
        goto B10;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void add_OnAPICallBackReponse(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Combine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnAPICompleted(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Combine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnAPIPreProcess(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Combine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnAPIPrepareReponse(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Combine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public UnityWebRequestClient get_HttpInfo()
    {
        return Result();
    }

    public A get_Request()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public B get_Response()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void remove_OnAPICallBackReponse(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnAPICompleted(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnAPIPreProcess(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnAPIPrepareReponse(APICore<A, B>.OnAPIEventHandler value)
    {
        UnresolvedCall();
        goto B3;

    B1:

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x22
        if (ArmCondition.EQ) goto B8;

    B3:
        System.Delegate.Remove(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x23 == 0) goto B1;
        UnresolvedCall();
        if (x0 != 0) goto B2;
        UnresolvedCall();

    B8:
        return;
    }

}
