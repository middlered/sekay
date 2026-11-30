// Sekai.Mysekai.MysekaiCharacterPositionCacheData
namespace Sekai.Mysekai;

class MysekaiCharacterPositionCacheData
{
    public MysekaiCharacterPositionCacheData()
    {
        TailCall(System.Object..ctor);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public static MysekaiCharacterPositionCacheData LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        return Result();
    }

    public static void SaveToStorage(MysekaiCharacterPositionCacheData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public Dictionary<int, Vector3> get_CharacterPositionData()
    {
        return Result();
    }

    public void set_CharacterPositionData(Dictionary<int, Vector3> value)
    {
        TailCall(Unresolved);
    }

}
