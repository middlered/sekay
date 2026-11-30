// Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache
namespace Sekai.CharacterArchive.Mysekai;

class CharacterArchiveMysekaiCharacterTalkDataCache
{
    public CharacterArchiveMysekaiCharacterTalkDataCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    public bool ExistsTalkData(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);

    B4:
        return Result();
    }

    public CharacterArchiveMysekaiCharacterTalkData[] GetMysekaiCharacterTalks(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsSameDataVersion(ApplicationLocalVersionData versionData)
    {
        if (x1 == 0) goto B2;
        TailCall(System.String.op_Equality);

    B2:
        UnresolvedCall();
    }

    public static CharacterArchiveMysekaiCharacterTalkDataCache LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<CharacterArchive.Mysekai.CharacterArchiveMysekaiCharacterTalkDataCache>(/* … */);
        return Result();
    }

    public static void SaveToStorage(CharacterArchiveMysekaiCharacterTalkDataCache characterTalkDataCache)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);
    }

    public void SetTalkData(int gameCharacterId, CharacterArchiveMysekaiCharacterTalkData[] talks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateMasterDataVersion(ApplicationLocalVersionData versionData)
    {
        if (x1 == 0) goto B6;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
