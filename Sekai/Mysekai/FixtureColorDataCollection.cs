// Sekai.Mysekai.FixtureColorDataCollection
namespace Sekai.Mysekai;

class FixtureColorDataCollection
{
    public FixtureColorDataCollection(FixtureColorData[] colors)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public FixtureColorData Get(MysekaiFixtureColorId colorTextureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MysekaiFixtureColorId.AsArrayIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B10;
        if (x20 == 0) goto B24;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.LT) goto B18;

    B6:
        if (x19 == 0) goto B24;
        MysekaiFixtureColorId.op_Explicit(/* … */);
        MysekaiFixtureColorId.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;
        goto B18;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B12:
        if (w8 == 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:

    B19:
        return Result();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B24:
        UnresolvedCall();
    }

}
