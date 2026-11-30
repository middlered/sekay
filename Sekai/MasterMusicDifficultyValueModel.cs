// Sekai.MasterMusicDifficultyValueModel
namespace Sekai;

class MasterMusicDifficultyValueModel
{
    public MasterMusicDifficultyValueModel(MasterMusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B6;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B7;

    B5:
        // cmp w8, #6
        return Result();

    B6:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        // cmp w9, w8
        return Result();
    }

    public override int GetHashCode()
    {
        return Result();
    }

}
