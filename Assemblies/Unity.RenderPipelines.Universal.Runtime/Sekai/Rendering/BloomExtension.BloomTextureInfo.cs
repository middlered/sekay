// Sekai.Rendering.BloomExtension.BloomTextureInfo
namespace Sekai.Rendering;

class BloomExtension.BloomTextureInfo
{
    public BloomTextureInfo(int width, int height, Rect texMap)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (w1 == 0) goto B41;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w1, #2
        if (ArmCondition.LS) goto B41;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        // cmp w11, #1
        if (ArmCondition.LT) goto B19;
        if (x9 == 0) goto B47;
        // cmp x12, x10
        // cmp x14, #8
        if (ArmCondition.LO) goto B15;
        // cmp x13, x15
        // ccmp x12, x16, #2, lo
        if (ArmCondition.LO) goto B15;

    B13:
        if (ArmCondition.NE) goto B13;
        goto B16;

    B15:

    B16:

    B17:
        if (x10 == 0) goto B41;
        if (x11 != 0) goto B17;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (w1 == 0) goto B41;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w1, #2
        if (ArmCondition.LS) goto B41;
        // cmp w1, #3
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;

    B26:
        // cmp x28, x9
        if (ArmCondition.GE) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x27 == 0) goto B47;
        // cmp x28, x8
        if (ArmCondition.HS) goto B41;
        if (x8 != 0) goto B26;

    B47:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (w9 == 0) goto B41;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B41;
        // cmp w9, #2
        if (ArmCondition.LS) goto B41;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B41;
        // cmp w9, #4
        if (ArmCondition.LS) goto B41;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B41;
        return Result();

    B41:
        UnresolvedCall();
    }

}
