// Sekai.Timeline.Common.ReferenceFloatBlend
namespace Sekai.Timeline.Common;

class ReferenceFloatBlend
{
    public ReferenceFloatBlend(float d = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Timeline.Common.BlendBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
