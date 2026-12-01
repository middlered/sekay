// Sekai.Core.VirtualLive.GyroCamera.LockOnParam
namespace Sekai.Core.VirtualLive;

class GyroCamera.LockOnParam
{
    public LockOnParam()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<Core.ValueController>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(System.Object..ctor);
    }

}
