// Sekai.UIPartsSmallCharacterIconConfigurationFactory
namespace Sekai;

class UIPartsSmallCharacterIconConfigurationFactory
{
    public static IUIPartsSmallCharacterIconConfiguration Create(Character2DModel character2D, SpriteAtlas characterIconAtlas)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<GameCharacterSmallIconConfiguration>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        CallConstructor<SubGameCharacterSmallIconConfiguration>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

}
