// Sekai.Core.CharacterStencilDataFactory
namespace Sekai.Core;

class CharacterStencilDataFactory
{
    public static CharacterMaterialData Create(CharacterMaterialType type, int formationId)
    {
        // cmp w0, #8
        if (ArmCondition.HI) goto B3;
        TailJumpIndirect(x16);
        goto B5;

    B3:
        goto B5;

    B5:
        return Result();
    }

}
