// Sekai.MVSaveSettingUtility.MVCacheKey
namespace Sekai;

class MVSaveSettingUtility.MVCacheKey
{
    public MVCacheKey(int musicId, int variantId, bool isLegacy)
    {
        return Result();
    }

    public bool Equals(MVSaveSettingUtility.MVCacheKey other)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        // cmp w9, w8
        return Result();

    B2:
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;
        // cmp x8, x9
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.NE) goto B7;
        // cmp w9, w8
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        return Result();
    }

}
