// Sekai.HonorCustomize
namespace Sekai;

class HonorCustomize
{
    public HonorCustomize(int backgroundId, int wordId)
    {
        return Result();
    }

    public static HonorCustomize FromProfileHonor(UserProfileHonor profileHonor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B4:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B4;

    B7:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B11;
        goto B12;

    B11:

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_HasBackground()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_HasWord()
    {
        // cmp w8, #0
        return Result();
    }

}
