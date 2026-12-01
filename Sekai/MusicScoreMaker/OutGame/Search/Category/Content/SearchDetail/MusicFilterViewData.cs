// Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterViewData
namespace Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail;

class MusicFilterViewData
{
    public MusicFilterViewData()
    {
        TailCall(System.Object..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;
    }

    public void Setup()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.Search.Category.Content.SearchDetail.MusicFilterViewData.Clear);
    }

    public FilteredMusicElementData get_FilteredMusic()
    {
        return Result();
    }

    public FilteredMusicElementData[] get_FilteredMusicArray()
    {
        return Result();
    }

    public string get_FreeWord()
    {
        return Result();
    }

    public bool get_IsFiltered()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public void set_FilteredMusic(FilteredMusicElementData value)
    {
        TailCall(Unresolved);
    }

    public void set_FilteredMusicArray(FilteredMusicElementData[] value)
    {
        TailCall(Unresolved);
    }

    public void set_FreeWord(string value)
    {
        TailCall(Unresolved);
    }

}
