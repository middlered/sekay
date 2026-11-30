// Sekai.GlobalConstants
namespace Sekai;

class GlobalConstants
{
    static GlobalConstants()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public GlobalConstants()
    {
        TailCall(System.Object..ctor);
    }

}
