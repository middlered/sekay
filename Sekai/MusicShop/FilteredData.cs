// Sekai.MusicShop.FilteredData
namespace Sekai.MusicShop;

class FilteredData
{
    public FilteredData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<PublishedFilteredData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void SetData<T>(IReadOnlyList<T> viewDataList)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        MusicShopUtility.GetPublishedADList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.PublishedFilteredData.SetData);

    B4:
        UnresolvedCall();
    }

    public void Setup()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicShop.VocalTypeFilteredData.Setup);

    B5:
        UnresolvedCall();
    }

    public bool get_FilteredMusic()
    {
        if (w8 != 0) goto B19;
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B19;
        if (x19 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        // cmp w9, w8
        if (ArmCondition.NE) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        // cmp w9, w8
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        // cmp w9, w8
        return Result();

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

}
