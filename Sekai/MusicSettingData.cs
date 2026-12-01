// Sekai.MusicSettingData
namespace Sekai;

class MusicSettingData
{
    public MusicSettingData()
    {
        TailCall(System.Object..ctor);
    }

    public string GetCustomMusicScoreId(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Init()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void SetCustomMusicScoreId(MusicDifficulty difficulty, string customMusicScoreId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B6;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w8 == 0) goto B7;

    B3:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w8 != 0) goto B3;

    B7:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public Dictionary<int, string> get_CustomMusicScoreIds()
    {
        return Result();
    }

    public int get_VocalId()
    {
        return Result();
    }

    public void set_CustomMusicScoreIds(Dictionary<int, string> value)
    {
        TailCall(Unresolved);
    }

    public void set_VocalId(int value)
    {
        return;
    }

}
