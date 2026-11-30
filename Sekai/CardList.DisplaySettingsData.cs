// Sekai.CardList.DisplaySettingsData
namespace Sekai;

class CardList.DisplaySettingsData
{
    public DisplaySettingsData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B4:
        if (w8 == 0) goto B15;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B18;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B15:
        UnresolvedCall();
        goto B5;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;
    }

    public CardList.FilterAttribute get_FilterAttribute()
    {
        return Result();
    }

    public CardList.FilterEpisode get_FilterEpisode()
    {
        return Result();
    }

    public CardList.FilterType get_FilterType()
    {
        return Result();
    }

    public CardList.FilterUnit get_FilterUnit()
    {
        return Result();
    }

    public CardList.SortKey get_SortKey()
    {
        return Result();
    }

    public bool get_SortOrderByAsc()
    {
        return Result();
    }

    public int[] get_UnCheckedCharacterIds()
    {
        return Result();
    }

    public SkillFilterType[] get_UnCheckedSkillFilterTypes()
    {
        return Result();
    }

    public void set_FilterAttribute(CardList.FilterAttribute value)
    {
        return;
    }

    public void set_FilterEpisode(CardList.FilterEpisode value)
    {
        return;
    }

    public void set_FilterType(CardList.FilterType value)
    {
        return;
    }

    public void set_FilterUnit(CardList.FilterUnit value)
    {
        return;
    }

    public void set_SortKey(CardList.SortKey value)
    {
        return;
    }

    public void set_SortOrderByAsc(bool value)
    {
        return;
    }

    public void set_UnCheckedCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_UnCheckedSkillFilterTypes(SkillFilterType[] value)
    {
        TailCall(Unresolved);
    }

}
