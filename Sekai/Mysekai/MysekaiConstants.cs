// Sekai.Mysekai.MysekaiConstants
namespace Sekai.Mysekai;

class MysekaiConstants
{
    static MysekaiConstants()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public MysekaiConstants()
    {
        TailCall(System.Object..ctor);
    }

    public static Vector3 get_HALF_TILE_SIZE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();
    }

}
