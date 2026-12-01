// Sekai.Timeline.Common.ReferenceVector2Blend
namespace Sekai.Timeline.Common;

class ReferenceVector2Blend
{
    public ReferenceVector2Blend(Vector2 d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
