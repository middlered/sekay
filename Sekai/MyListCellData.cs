// Sekai.MyListCellData
namespace Sekai;

class MyListCellData
{
    public MyListCellData(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        CallConstructor<MusicItemData>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.CreateMusicPlayRecordData(/* … */);
        TailCall(Unresolved);
    }

    public MusicPlayRecordData get_RecordData()
    {
        return Result();
    }

    public void set_RecordData(MusicPlayRecordData value)
    {
        TailCall(Unresolved);
    }

}
