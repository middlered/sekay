// Sekai.Story.SideStory.SideStoryFilteredData
namespace Sekai.Story.SideStory;

class SideStoryFilteredData
{
    public SideStoryFilteredData(int characterId, IReadOnlyList<MasterCard> viewDataList)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PublishedFilteredData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        StoryViewUtility.GetPublishedADList(/* … */);
        if (x0 == 0) goto B13;
        PublishedFilteredData.SetData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacterList(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
    }

    public void SetSelectedCharacterIds(IReadOnlyList<int> characterIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    private int[] get_CharacterAllIds()
    {
        return Result();
    }

    public int get_FixedCharacterId()
    {
        return Result();
    }

    public bool get_IsAnyFiltered()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        if (x0 == 0) goto B8;
        _ = PublishedFilteredData.IsAD;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w8, w9
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_IsSelectedCharacterAll()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        // cmp w8, w9
        return Result();

    B3:
        UnresolvedCall();
    }

    public int[] get_SelectedCharacterIds()
    {
        return Result();
    }

    private void set_SelectedCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
