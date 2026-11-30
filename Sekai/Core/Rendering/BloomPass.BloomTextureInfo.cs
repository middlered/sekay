// Sekai.Core.Rendering.BloomPass.BloomTextureInfo
namespace Sekai.Core.Rendering;

class BloomPass.BloomTextureInfo
{
    public BloomTextureInfo(int width, int height, Rect texMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (w1 == 0) goto B42;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B42;
        // cmp w1, #2
        if (ArmCondition.LS) goto B42;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        // cmp w10, #1
        if (ArmCondition.LT) goto B19;
        if (x9 == 0) goto B41;
        // cmp x12, x10
        // cmp x12, #8
        if (ArmCondition.LO) goto B15;
        // cmp x13, x15
        // ccmp x14, x16, #2, lo
        if (ArmCondition.LO) goto B15;

    B13:
        if (ArmCondition.NE) goto B13;
        goto B16;

    B15:

    B16:

    B17:
        if (x10 == 0) goto B42;
        if (x11 != 0) goto B17;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (w1 == 0) goto B42;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B42;
        // cmp w1, #2
        if (ArmCondition.LS) goto B42;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;

    B26:
        // cmp x28, x9
        if (ArmCondition.GE) goto B33;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x27 == 0) goto B41;
        // cmp x28, x8
        if (ArmCondition.HS) goto B42;
        if (x8 != 0) goto B26;
        goto B41;

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (w9 == 0) goto B42;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B42;
        // cmp w9, #2
        if (ArmCondition.LS) goto B42;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B42;
        // cmp w9, #4
        if (ArmCondition.LS) goto B42;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B42;
        return Result();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

}
