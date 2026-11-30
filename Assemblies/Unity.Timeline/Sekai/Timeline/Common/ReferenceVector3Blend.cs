// Sekai.Timeline.Common.ReferenceVector3Blend
namespace Sekai.Timeline.Common;

class ReferenceVector3Blend
{
    public ReferenceVector3Blend(Vector3 d)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
