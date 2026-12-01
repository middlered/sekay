// Sekai.PostUserStampUseHistoryAPI
namespace Sekai;

class PostUserStampUseHistoryAPI
{
    public PostUserStampUseHistoryAPI(List<UserStampUseHistory> histories)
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
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserStampUseHistoryRequest>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public override string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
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
        System.Int64.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Call);
    }

    private void OnCallBack(APICore<UserStampUseHistoryRequest, SuiteUserCommonResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        UserDataManager.UpdateAll(/* … */);

    B8:
        if (x8 == 0) goto B10;
        TailJumpIndirect(x3);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
