// Sekai.Utility.EventItemUtility
namespace Sekai.Utility;

class EventItemUtility
{
    public static ValueTuple<MasterEventItem, Nullable<int>> GetMasterEventItem(MasterEvent masterEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        MasterEvent.IsWorldBloomEvent(/* … */);
        if (w0 == 0) goto B9;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        WorldBloomChapterUtility.GetOpenMasterWorldBloom(/* … */);
        if (x0 == 0) goto B7;
        goto B8;

    B7:
        WorldBloomChapterUtility.GetGameCharacterId(/* … */);

    B8:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterEventItemByEventIdAndCharacterId(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public static ValueTuple<MasterEventItem, Nullable<int>> GetMasterEventItem(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B5;
        Utility.EventItemUtility.GetMasterEventItem(/* … */);
        return Result();

    B5:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static UserEventItem GetUserEventItemByEventIdAndCharacterId(int eventId, Nullable<int> characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterEventItemByEventIdAndCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UserDataManager.GetUserEventItem);

    B6:
        UnresolvedCall();
    }

}
