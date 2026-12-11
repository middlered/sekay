// Sekai.DeviceStorageUtility
namespace Sekai;

class DeviceStorageUtility
{
    private static long DeviceStorage_GetAvailableBytes()
    {
        TailCall(Unresolved);
    }

    public static long GetAvailableBytes()
    {
        UnresolvedCall();
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
    }

}
