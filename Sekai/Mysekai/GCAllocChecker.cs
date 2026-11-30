// Sekai.Mysekai.GCAllocChecker
namespace Sekai.Mysekai;

class GCAllocChecker
{
    public static void Clear()
    {
        return;
    }

    public static string GetLogMessage(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static void Register(string data)
    {
        return;
    }

    public static int get_Count()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static void set_Count(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
