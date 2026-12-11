// Sekai.SortFilterSettingData
namespace Sekai;

class SortFilterSettingData
{
    public SortFilterSettingData()
    {
        TailCall(System.Object..ctor);
    }

    public void SetSortOrderBy(SortOrderBy sortOrderBy)
    {
        if (w1 == 0) goto B3;
        // cmp w1, #1
        if (ArmCondition.NE) goto B5;
        goto B4;

    B3:

    B4:

    B5:
        return;
    }

    public CardList.FilterAnotherCutIn get_FilterAnotherCutIn()
    {
        return Result();
    }

    public CardList.FilterAttribute get_FilterAttribute()
    {
        return Result();
    }

    public CardList.FilterCostumeType[] get_FilterCostumeTypes()
    {
        return Result();
    }

    public CardList.FilterEpisode get_FilterEpisode()
    {
        return Result();
    }

    public CardList.FilterIllustVariant[] get_FilterIllustVariants()
    {
        return Result();
    }

    public CardList.FilterMemorial get_FilterMemorial()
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

    public SortOrderBy get_SortOrderBy()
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

    public CardRarityFilterType[] get_UnCheckedFilterRarityTypes()
    {
        return Result();
    }

    public SkillFilterType[] get_unCheckedFilterSkillTypes()
    {
        return Result();
    }

    public void set_FilterAnotherCutIn(CardList.FilterAnotherCutIn value)
    {
        return;
    }

    public void set_FilterAttribute(CardList.FilterAttribute value)
    {
        return;
    }

    public void set_FilterCostumeTypes(CardList.FilterCostumeType[] value)
    {
        TailCall(Unresolved);
    }

    public void set_FilterEpisode(CardList.FilterEpisode value)
    {
        return;
    }

    public void set_FilterIllustVariants(CardList.FilterIllustVariant[] value)
    {
        TailCall(Unresolved);
    }

    public void set_FilterMemorial(CardList.FilterMemorial value)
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

    public void set_UnCheckedFilterRarityTypes(CardRarityFilterType[] value)
    {
        TailCall(Unresolved);
    }

    public void set_unCheckedFilterSkillTypes(SkillFilterType[] value)
    {
        TailCall(Unresolved);
    }

}
