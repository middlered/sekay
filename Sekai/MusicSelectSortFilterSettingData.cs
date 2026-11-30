// Sekai.MusicSelectSortFilterSettingData
namespace Sekai;

class MusicSelectSortFilterSettingData
{
    public MusicSelectSortFilterSettingData()
    {
        TailCall(System.Object..ctor);
    }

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
