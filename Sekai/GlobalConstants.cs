// Sekai.GlobalConstants
namespace Sekai;

class GlobalConstants
{
    static GlobalConstants()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public GlobalConstants()
    {
        TailCall(System.Object..ctor);
    }

}
