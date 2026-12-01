// Sekai.Mysekai.ContentList.ContentSortFilterConfig
namespace Sekai.Mysekai.ContentList;

class ContentSortFilterConfig
{
    public ContentSortFilterConfig()
    {
        TailCall(System.Object..ctor);
    }

    private ContentSortFilterConfig.MysekaiInventorySortFilterConfig CreateDefaultSortFilterConfig(ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #0x14
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Load(ContentListType pageKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B15;
        if (x8 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B15;

    B5:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w20, #0x14
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    public void Save(ContentListType pageKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public ContentSortFilterConfig.MysekaiInventorySortFilterConfig get_Config()
    {
        return Result();
    }

    public void set_Config(ContentSortFilterConfig.MysekaiInventorySortFilterConfig value)
    {
        TailCall(Unresolved);
    }

}
