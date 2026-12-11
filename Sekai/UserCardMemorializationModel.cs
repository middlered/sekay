// Sekai.UserCardMemorializationModel
namespace Sekai;

class UserCardMemorializationModel
{
    public UserCardMemorializationModel(UserCardMemorialization userData)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public UserCardMemorializationModel(int cardMemorializationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetUserCardMemorialization(/* … */);
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public static UserCardMemorializationModel CreateModel(MasterCardMemorialization master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserCardMemorialization(/* … */);
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public UserCardMemorializationModel DeepCopy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<ApiData.UserCardMemorialization>(/* … */);
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_CardMemorializationId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_IsAnimated()
    {
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

    public bool get_IsMemorialized()
    {
        // cmp x8, #0
        return Result();
    }

}
