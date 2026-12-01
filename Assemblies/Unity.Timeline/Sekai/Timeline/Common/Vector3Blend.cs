// Sekai.Timeline.Common.Vector3Blend
namespace Sekai.Timeline.Common;

class Vector3Blend
{
    public Vector3Blend(Vector3 d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    protected override Vector3 CalcLerp(Vector3 begin, Vector3 end, float t)
    {
        // fcmp s6, s7
        // fcmp s6, #0.0
        return Result();
    }

}
