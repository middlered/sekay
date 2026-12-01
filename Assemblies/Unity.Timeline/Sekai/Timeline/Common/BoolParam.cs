// Sekai.Timeline.Common.BoolParam
namespace Sekai.Timeline.Common;

class BoolParam
{
    public BoolParam(bool d = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<Timeline.Common.ParamBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

}
