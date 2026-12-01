// Sekai.MusicSelectSortFilterConfigBase
namespace Sekai;

class MusicSelectSortFilterConfigBase
{
    protected MusicSelectSortFilterConfigBase()
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        TailCall(Sekai.MusicSelectSortFilterConfigBase.OnLoaded);
    }

    public bool IsFiltered()
    {
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B3;
        return Result();

    B3:
        if (w9 == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B7;
        // cmp w8, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    private void OnLoaded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B5;
        return;

    B5:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B15:
        UnresolvedCall();
    }

    public void SetFilterType(MusicSelectClearFilterType clearFilterType, MusicSelectMusicFilterType musicFilterType, MusicSelectMVFilterType[] unCheckedFilterMVTypes)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetSortType(MusicSelectSortType sortType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public MusicSelectSortFilterSettingData get_SettingDataConfig()
    {
        return Result();
    }

    public void set_SettingDataConfig(MusicSelectSortFilterSettingData value)
    {
        TailCall(Unresolved);
    }

}
