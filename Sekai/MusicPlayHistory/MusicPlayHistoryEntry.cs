// Sekai.MusicPlayHistory.MusicPlayHistoryEntry
namespace Sekai.MusicPlayHistory;

class MusicPlayHistoryEntry
{
    public MusicPlayHistoryEntry()
    {
        TailCall(System.Object..ctor);
    }

    public MusicPlayHistoryEntry(int musicId, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTimeOffset.UtcNow;
        System.DateTimeOffset.ToUnixTimeSeconds(/* … */);
        return Result();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    public int get_MusicId()
    {
        return Result();
    }

    public long get_PlayedAtUnixTime()
    {
        return Result();
    }

    public void set_Difficulty(MusicDifficulty value)
    {
        return;
    }

    public void set_MusicId(int value)
    {
        return;
    }

    public void set_PlayedAtUnixTime(long value)
    {
        return;
    }

}
