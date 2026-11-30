// Sekai.MusicSelectFilterSortDialogBase.SettingData
namespace Sekai;

class MusicSelectFilterSortDialogBase.SettingData
{
    public MusicSelectClearFilterType get_ClearFilterType()
    {
        return Result();
    }

    public MusicSelectMusicFilterType get_MusicFilterType()
    {
        return Result();
    }

    public MusicSelectSortType get_SortType()
    {
        return Result();
    }

    public MusicSelectMVFilterType[] get_UnCheckedFilterMVTypes()
    {
        return Result();
    }

    public void set_ClearFilterType(MusicSelectClearFilterType value)
    {
        return;
    }

    public void set_MusicFilterType(MusicSelectMusicFilterType value)
    {
        return;
    }

    public void set_SortType(MusicSelectSortType value)
    {
        return;
    }

    public void set_UnCheckedFilterMVTypes(MusicSelectMVFilterType[] value)
    {
        TailCall(Unresolved);
    }

}
