// Sekai.Core.CharacterStencilDataFactory
namespace Sekai.Core;

class CharacterStencilDataFactory
{
    public static CharacterMaterialData Create(CharacterMaterialType type, int formationId)
    {
        // cmp w0, #8
        if (ArmCondition.HI) goto B13;
        // tst w12, w13
        if (ArmCondition.EQ) goto B9;

    B8:
        goto B17;

    B9:
        // tst w12, #0xc
        if (ArmCondition.EQ) goto B11;
        goto B3;

    B11:
        // cmp w0, #5
        if (ArmCondition.NE) goto B13;
        goto B17;

    B13:
        if (w0 == 0) goto B8;
        // cmp w0, #1
        if (ArmCondition.NE) goto B16;

    B3:
        goto B17;

    B16:

    B17:
        return Result();
    }

}
