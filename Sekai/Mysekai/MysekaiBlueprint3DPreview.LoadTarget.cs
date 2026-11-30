// Sekai.Mysekai.MysekaiBlueprint3DPreview.LoadTarget
namespace Sekai.Mysekai;

class MysekaiBlueprint3DPreview.LoadTarget
{
    public LoadTarget(MysekaiBlueprint3DPreview.LoadTarget.LoadTypeEnum loadType, int id, int colorId)
    {
        return Result();
    }

    public bool Equals(MysekaiBlueprint3DPreview.LoadTarget other)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B3;
        // cmp w9, w8
        if (ArmCondition.NE) goto B3;
        // cmp w8, w2
        return Result();

    B3:
        return Result();
    }

    public override int GetHashCode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.HashCode.Combine<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

}
