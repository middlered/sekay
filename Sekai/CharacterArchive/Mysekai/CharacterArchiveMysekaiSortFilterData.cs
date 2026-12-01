// Sekai.CharacterArchive.Mysekai.CharacterArchiveMysekaiSortFilterData
namespace Sekai.CharacterArchive.Mysekai;

class CharacterArchiveMysekaiSortFilterData
{
    public CharacterArchiveMysekaiSortFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetFilterData(CharacterArchiveMysekaiSortFilterData.ReadStatus readStatus, int[] unCheckedCharacterIds)
    {
        TailCall(Unresolved);
    }

    public void SetSortOrder(SortOrderBy orderBy)
    {
        return;
    }

    public void SetUnitType(UnitType filterUnitType)
    {
        return;
    }

    public bool get_IsEnabledFilter()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B8;
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

}
