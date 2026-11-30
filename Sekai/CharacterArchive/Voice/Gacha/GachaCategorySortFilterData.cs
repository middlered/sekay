// Sekai.CharacterArchive.Voice.Gacha.GachaCategorySortFilterData
namespace Sekai.CharacterArchive.Voice.Gacha;

class GachaCategorySortFilterData
{
    public GachaCategorySortFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B9;
        _ = System.Array.Length;
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public void SetFilterData(List<GachaCategorySortFilterData.RarityType> rarityTypes, GachaCategorySortFilterData.AcquisitionStatus acquisitionStatus)
    {
        UnresolvedCall();
        return;
    }

    public void SetSortOrder(SortOrderBy orderBy)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        return;

    B2:
        UnresolvedCall();
    }

    public void SetSortType(GachaCategorySortFilterData.SortType sortType)
    {
        return;
    }

    public bool get_IsEnabledFilter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w8, w9
        if (ArmCondition.GE) goto B5;
        return Result();

    B5:
        // cmp w8, #0
        return Result();

    B6:
        UnresolvedCall();
    }

}
