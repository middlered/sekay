// Sekai.CollectionGachaResaleShopSortFilterConfig
namespace Sekai;

class CollectionGachaResaleShopSortFilterConfig
{
    public CollectionGachaResaleShopSortFilterConfig(int[] publishedAdList, CollectionGachaSortFilterSettingData settingData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B10;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<PublishedFilteredData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        PublishedFilteredData.SetData(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.PublishedFilteredData.SetPublishedAd);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public CollectionGachaResaleShopSortFilterConfig Copy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        System.Array.Copy(/* … */);
        UnresolvedCall();
        CallConstructor<CollectionGachaSortFilterSettingData>(/* … */);
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        if (x9 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CollectionGachaResaleShopSortFilterConfig>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void SetPublishedData(PublishedFilteredData publishedData)
    {
        UnresolvedCall();
        if (x19 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public bool get_IsFiltered()
    {
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    public PublishedFilteredData get_PublishedData()
    {
        return Result();
    }

    public CollectionGachaSortFilterSettingData get_SettingData()
    {
        return Result();
    }

    public SortOrderBy get_SortOrderBy()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int[] get_UnCheckedCharacterIds()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_PublishedData(PublishedFilteredData value)
    {
        TailCall(Unresolved);
    }

    public void set_SortOrderBy(SortOrderBy value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_UnCheckedCharacterIds(int[] value)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

}
