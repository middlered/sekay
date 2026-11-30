// Sekai.MusicSelectSortFilterData
namespace Sekai;

class MusicSelectSortFilterData
{
    public MusicSelectSortFilterData(MusicSelectSortFilterConfigBase config)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public bool IsFiltered()
    {
        if (x0 == 0) goto B4;
        MusicSelectSortFilterConfigBase.IsFiltered(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        System.String.IsNullOrEmpty(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Save()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void SetFilterType(MusicSelectClearFilterType clearFilterType, MusicSelectMusicFilterType musicFilterType, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicSelectSortFilterConfigBase.SetFilterType);

    B2:
        UnresolvedCall();
    }

    public void SetFilterType(MusicSelectFilterSortDialogBase.SettingData settingData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicSelectSortFilterConfigBase.SetFilterType);

    B2:
        UnresolvedCall();
    }

    public void SetFreeWordFilterSetting(string freeWord)
    {
        TailCall(Unresolved);
    }

    public void SetSortType(MusicSelectSortType sortType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicSelectSortFilterConfigBase.SetSortType);

    B2:
        UnresolvedCall();
    }

    public MusicSelectClearFilterType get_ClearFilterType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public string get_FreeWordFilterSetting()
    {
        return Result();
    }

    public bool get_IsFilteredFreeWord()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public MusicSelectMusicFilterType get_MusicFilterType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MusicSelectSortType get_SortType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MusicSelectMVFilterType[] get_UnCheckedFilterMVTypes()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private void set_FreeWordFilterSetting(string value)
    {
        TailCall(Unresolved);
    }

}
