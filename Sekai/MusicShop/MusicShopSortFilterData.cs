// Sekai.MusicShop.MusicShopSortFilterData
namespace Sekai.MusicShop;

class MusicShopSortFilterData
{
    public MusicShopSortFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<MusicShop.FilteredData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void Load()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        if (w8 != 0) goto B10;
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x8 != 0) goto B9;
        goto B11;

    B2:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x8 != 0) goto B9;
        goto B11;

    B6:
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;

    B9:
        TailCall(Unresolved);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Save()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        if (w8 != 0) goto B10;
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B9;
        goto B11;

    B2:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B9;
        goto B11;

    B6:
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B9:
        UnresolvedCall();

    B10:
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B11:
        UnresolvedCall();
    }

    public void Setup(MusicShopSortFilterData.FilterType type)
    {
        MusicShop.MusicShopSortFilterData.Load(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicShop.VocalTypeFilteredData.Setup);

    B3:
        UnresolvedCall();
    }

}
