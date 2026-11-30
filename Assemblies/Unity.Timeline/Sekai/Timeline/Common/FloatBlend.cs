// Sekai.Timeline.Common.FloatBlend
namespace Sekai.Timeline.Common;

class FloatBlend
{
    public FloatBlend(float d = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    protected override float CalcLerp(float begin, float end, float t)
    {
        // fcmp s2, s3
        // fcmp s2, #0.0
        return Result();
    }

}
