// Sekai.Core.Live.LiveLogic.InputLogInfo
namespace Sekai.Core.Live;

class LiveLogic.InputLogInfo
{
    public InputLogInfo(LiveTouch[] buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

}
