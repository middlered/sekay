// Sekai.GetUserColorfulPassAPI
namespace Sekai;

class GetUserColorfulPassAPI
{
    public GetUserColorfulPassAPI()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x1 == 0) goto B9;
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();

    B7:

    B8:
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private void OnCallBack(APICore<EmptyRequest, UserColorfulPassReceiveResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B14;
        UserDataManager.UpdateColorfulPass(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        UserDataManager.UpdateUserColorfulPassV2(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x21 == 0) goto B14;
        UserDataManager.UpdateUserOfflineEvents(/* … */);

    B11:
        if (x8 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

}
