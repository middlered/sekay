// Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
namespace Sekai;

class APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
{
    static APICaller()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<EmptyRequest>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B10:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected APICaller()
    {
        TailCall(System.Object..ctor);
    }

    public virtual void AddCallback(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        System.Delegate.Combine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnresolvedCall();
        if (x0 != 0) goto B6;
        UnresolvedCall();

    B5:

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Unresolved);

    B11:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public virtual void AddExecuteBehaviour(APIExecuteBehaviourParam param)
    {
        TailCall(Unresolved);
    }

    protected string Call(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true, Dictionary<string, string> optionalHeader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #0
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if ((w20 & (1UL << 31)) != 0) goto B5;

    B5:
        APIManager.CallAPI<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected string CallFirst(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true, Dictionary<string, string> optionalHeader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #0
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if ((w20 & (1UL << 31)) != 0) goto B5;

    B5:
        APIManager.CallAPIFirst<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected string CallFullURL(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, APICore<A, B>.OnAPIEventHandler onPreProcess, bool isUnarchive = true, Dictionary<string, string> headers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w21, #0
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if ((w21 & (1UL << 31)) != 0) goto B11;

    B11:
        APIManager.CallAPIFull<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public virtual void ClearCallBack()
    {
        TailCall(Unresolved);
    }

    public virtual string ExecuteFirst(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected string StubCall(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w27, #0
        UnresolvedCall();
        if (x26 == 0) goto B7;
        if ((w27 & (1UL << 31)) != 0) goto B5;

    B5:
        APIManager.CallStubAPI<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected string StubCallFullPath(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w27, #0
        UnresolvedCall();
        if (x26 == 0) goto B7;
        if ((w27 & (1UL << 31)) != 0) goto B5;

    B5:
        APIManager.CallStubAPIFullPath<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

}
