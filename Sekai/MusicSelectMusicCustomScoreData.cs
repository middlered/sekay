// Sekai.MusicSelectMusicCustomScoreData
namespace Sekai;

class MusicSelectMusicCustomScoreData
{
    public MusicSelectMusicCustomScoreData(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public bool HasSelectableCustomMusicScore(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool HasSelectedCustomMusicScore(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, #0

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> get_SelectableCustomMusicScoreListDic()
    {
        return Result();
    }

    public Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> get_SelectedCustomMusicScoreDic()
    {
        return Result();
    }

    public void set_SelectableCustomMusicScoreListDic(Dictionary<MusicDifficulty, List<UserCustomMusicScorePublishedResponse>> value)
    {
        TailCall(Unresolved);
    }

    public void set_SelectedCustomMusicScoreDic(Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> value)
    {
        TailCall(Unresolved);
    }

}
