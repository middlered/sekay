// Sekai.CharacterArchive.CharacterArchiveSortFilterDialogBase
namespace Sekai.CharacterArchive;

class CharacterArchiveSortFilterDialogBase
{
    public CharacterArchiveSortFilterDialogBase()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public CardRarityFilterType[] GetFilterRarity()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterArchiveSortFilterData.FilterReadStatus GetFilterReadStatus()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterArchiveSortFilterData.FilterReleaseStatus GetFilterReleaseStatus()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterArchiveSortFilterData GetNewSetting()
    {
        return Result();
    }

    public CharacterArchiveSortFilterData.OrderBy GetOrderBy()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterArchiveSortFilterData.SortMember GetSortMember()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int[] GetUnCheckedCharacterIds()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Setup(CharacterArchiveSortFilterData setting, int ownerCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveSortFilterData>(/* … */);
        if (x20 == 0) goto B28;
        if (x1 != 0) goto B10;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B6:
        if (w8 == 0) goto B22;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:

    B10:
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (x1 != 0) goto B18;
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B14:
        if (w8 == 0) goto B26;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        if (x19 == 0) goto B28;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B28:
        UnresolvedCall();
    }

}
