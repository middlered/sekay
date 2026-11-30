// Sekai.Timeline.Common.ColorBlend
namespace Sekai.Timeline.Common;

class ColorBlend
{
    public ColorBlend(Color d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    protected override Color CalcLerp(Color begin, Color end, float t)
    {
        // fcmp s16, s17
        // fcmp s16, #0.0
        return Result();
    }

}
