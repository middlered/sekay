// Sekai.Streaming.Api
namespace Sekai.Streaming;

class Api
{
    public Api()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnFinishGetSystemAPI(APICore<EmptyRequest, SystemResponse> apiCore, Action<SystemResponse> onSuccess, Action onFailure)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B10;
        TailJumpIndirect(x3);

    B7:
        if (x21 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public static void SendWebRequest(string apiName, Action<SystemResponse> onSuccess, Action onFailure)
    {
        // Generated implementations: 1, 108 bytes total.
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
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B7:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B14;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.DontDestroyOnLoad(/* … */);

    B12:
        UnresolvedCall();
        CallConstructor<GetSystemAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

}
