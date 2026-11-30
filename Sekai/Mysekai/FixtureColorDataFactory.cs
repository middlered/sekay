// Sekai.Mysekai.FixtureColorDataFactory
namespace Sekai.Mysekai;

class FixtureColorDataFactory
{
    public static FixtureColorData Create(MasterMysekaiFixture masterFixture, MasterMysekaiFixtureAnotherColor masterFixtureAnotherColor, int fixtureColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B13;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B15;
        if (x22 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B7:
        if (w8 == 0) goto B27;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        goto B15;

    B13:
        if (x22 == 0) goto B17;

    B15:
        UnresolvedCall();

    B16:
        CallConstructor<Mysekai.FixtureColorData>(/* … */);
        return Result();

    B17:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B19:
        if (w8 == 0) goto B31;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        goto B16;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B33:
        UnresolvedCall();
    }

}
