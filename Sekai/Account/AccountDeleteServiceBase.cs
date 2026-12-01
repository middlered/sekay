// Sekai.Account.AccountDeleteServiceBase
namespace Sekai.Account;

class AccountDeleteServiceBase
{
    protected AccountDeleteServiceBase(Action onSucceeded, Action onFailed)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void DeleteAccount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.IsPlatformLinked(/* … */);
        if (w0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x3);

    B5:
        TailCall(Sekai.Account.AccountDeleteServiceBase.DeleteUser);

    B6:
        UnresolvedCall();
    }

    private void DeleteUser(APICore<EmptyRequest, UserInheritResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<PostUserDeactivateAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private APIErrorHandleActionAssign ErrorHandledPlatformGamedata(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.HI) goto B12;
        Account.AccountDeleteServiceBase.DeleteUser(/* … */);
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B12:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void ExecuteGetPlatformGameDataAPI(bool isSucceededPreparation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B5;
        UnresolvedCall();
        CallConstructor<GetPlatformGamedataAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B5:
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteLinkRelease(APICore<EmptyRequest, UserGamedata> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        CallConstructor<DeleteUserPlatformInheritAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ExecuteUserDeactivate(APICore<EmptyRequest, EmptyResponse> param)
    {
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
