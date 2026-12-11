// Sekai.UserOfflineEventService
namespace Sekai;

class UserOfflineEventService
{
    public UserOfflineEventService()
    {
        TailCall(System.Object..ctor);
    }

    public static void PostUserOfflineEvent(long userId, int offlineEventId, APICore<A, B>.OnAPIEventHandler callBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
