// Sekai.Timeline.Common.ReferenceBoolParam
namespace Sekai.Timeline.Common;

class ReferenceBoolParam
{
    public ReferenceBoolParam(bool d = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Timeline.Common.ParamBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
