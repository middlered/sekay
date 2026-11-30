// Sekai.Mysekai.BGMFilterData
namespace Sekai.Mysekai;

class BGMFilterData
{
    public BGMFilterData()
    {
        TailCall(System.Object..ctor);
    }

    public static BGMFilterData LoadFromStorage()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public static void SaveToStorage(BGMFilterData filteredData)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B2;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B2:
        UnresolvedCall();
    }

    public bool get_IsFiltered()
    {
        if (x8 == 0) goto B3;
        // cmp w8, #0
        if (ArmCondition.LE) goto B3;
        return Result();

    B3:
        if (w8 == 0) goto B5;
        return Result();

    B5:
        // cmp w8, #0
        return Result();
    }

    public MusicSelectMusicFilterType get_MusicSelectMusicFilterType()
    {
        return Result();
    }

    public int[] get_UnCheckedCharacterIds()
    {
        return Result();
    }

    public bool get_VirtualSingerOutSide()
    {
        return Result();
    }

    public void set_MusicSelectMusicFilterType(MusicSelectMusicFilterType value)
    {
        return;
    }

    public void set_UnCheckedCharacterIds(int[] value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualSingerOutSide(bool value)
    {
        return;
    }

}
