// Sekai.MasterRankMatchSeasonTierMusic.EqualityComparerByMusic
namespace Sekai;

class MasterRankMatchSeasonTierMusic.EqualityComparerByMusic
{
    public EqualityComparerByMusic()
    {
        TailCall(System.Object..ctor);
    }

    public bool Equals(MasterRankMatchSeasonTierMusic x, MasterRankMatchSeasonTierMusic y)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x20, x19
        if (ArmCondition.EQ) goto B9;
        if (x20 == 0) goto B8;
        if (x19 == 0) goto B8;
        System.Object.GetType(/* … */);
        System.Object.GetType(/* … */);
        if (w8 == 0) goto B10;
        System.Type.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        System.Type.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B11:
        // cmp w8, w9
        return Result();
    }

    public int GetHashCode(MasterRankMatchSeasonTierMusic obj)
    {
        if (x1 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
