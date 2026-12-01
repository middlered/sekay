// Sekai.CharacterArchive.Voice.Live.LiveCategorySortFilterData
namespace Sekai.CharacterArchive.Voice.Live;

class LiveCategorySortFilterData
{
    public LiveCategorySortFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetFilterData(LiveCategorySortFilterData.ReadStatus readStatus, LiveCategorySortFilterData.VoiceType voiceType, int[] unCheckedCharacterIds)
    {
        TailCall(Unresolved);
    }

    public void SetSortOrder(LiveCategorySortFilterData.OrderBy orderBy)
    {
        return;
    }

    public void SetUnitType(UnitType unitType)
    {
        return;
    }

    public bool get_IsEnabledFilter()
    {
        if (w8 == 0) goto B8;
        return Result();

    B8:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if (x8 == 0) goto B11;
        // cmp w8, #0
        return Result();

    B11:
        UnresolvedCall();
    }

}
