// Sekai.UserMusicMyListService
namespace Sekai;

class UserMusicMyListService
{
    public UserMusicMyListService()
    {
        TailCall(System.Object..ctor);
    }

    public static void PatchMusicMyList(int num, APICore<A, B>.OnAPIEventHandler callBack)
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
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static void PutMusicMyList(int num, string name, int[] ids, APICore<A, B>.OnAPIEventHandler callBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.RemoveNewlineCharacter(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

}
