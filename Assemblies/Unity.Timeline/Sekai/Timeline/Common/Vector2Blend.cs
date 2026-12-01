// Sekai.Timeline.Common.Vector2Blend
namespace Sekai.Timeline.Common;

class Vector2Blend
{
    public Vector2Blend(Vector2 d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    protected override Vector2 CalcLerp(Vector2 begin, Vector2 end, float t)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
        return Result();
    }

}
