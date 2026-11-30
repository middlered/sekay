// Sekai.Core.VirtualLive.GyroCamera.LockOnParam
namespace Sekai.Core.VirtualLive;

class GyroCamera.LockOnParam
{
    public LockOnParam()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Core.ValueController>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(System.Object..ctor);
    }

}
