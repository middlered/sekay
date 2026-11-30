// Sekai.Mysekai.BGMSelectModel
namespace Sekai.Mysekai;

class BGMSelectModel
{
    public BGMSelectModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBGMSelectSortFilterDataModel>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public bool get_HasSelectedMusicRecordModel()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsSelectBgmPlaying()
    {
        return Result();
    }

    public void set_IsSelectBgmPlaying(bool value)
    {
        return;
    }

}
