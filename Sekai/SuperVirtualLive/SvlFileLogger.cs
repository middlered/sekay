// Sekai.SuperVirtualLive.SvlFileLogger
namespace Sekai.SuperVirtualLive;

class SvlFileLogger
{
    public SvlFileLogger()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        return;
    }

    public static bool IsInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, #0
        return Result();
    }

    public static SvlFileLogger get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
