// Sekai.UserInformationUtility
namespace Sekai;

class UserInformationUtility
{
    public static void UpdateLoginStatus(LoginStatus loginStatus, APICore<A, B>.OnAPIEventHandler onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PutUserLoginStatusAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public static void UpdateUserConfig(bool isDisplay, FriendRequestStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PostUserConfigRequest>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserConfigAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

}
