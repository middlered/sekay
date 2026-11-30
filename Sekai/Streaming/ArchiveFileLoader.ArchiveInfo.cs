// Sekai.Streaming.ArchiveFileLoader.ArchiveInfo
namespace Sekai.Streaming;

class ArchiveFileLoader.ArchiveInfo
{
    public ArchiveInfo(long start, long end, string fileName)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public bool Contains(long start, long end)
    {
        // cmp x8, x1
        if (ArmCondition.GT) goto B2;
        // cmp x9, x1
        if (ArmCondition.GT) goto B6;

    B2:
        // cmp x8, x2
        if (ArmCondition.GT) goto B4;
        // cmp x9, x2
        if (ArmCondition.GT) goto B6;

    B4:
        // cmp x8, x1
        // ccmp x8, x2, #0, ge
        if (ArmCondition.LT) goto B6;
        // cmp x8, x1
        // ccmp x8, x2, #0, ge
        return Result();

    B6:
        return Result();
    }

    public bool Contains(long ticks)
    {
        // cmp x8, x1
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        // cmp x8, x1
        return Result();
    }

}
