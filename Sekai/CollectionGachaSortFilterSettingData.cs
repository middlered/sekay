// Sekai.CollectionGachaSortFilterSettingData
namespace Sekai;

class CollectionGachaSortFilterSettingData
{
    public CollectionGachaSortFilterSettingData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;
    }

    public int get_PublishedAd()
    {
        return Result();
    }

    public PublishedFilteredData.FilteredType get_PublishedFilteredType()
    {
        return Result();
    }

    public SortOrderBy get_SortOrderBy()
    {
        return Result();
    }

    public int[] get_UnCheckedCharacterIds()
    {
        return Result();
    }

    public void set_PublishedAd(int value)
    {
        return;
    }

    public void set_PublishedFilteredType(PublishedFilteredData.FilteredType value)
    {
        return;
    }

    public void set_SortOrderBy(SortOrderBy value)
    {
        return;
    }

    public void set_UnCheckedCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

}
