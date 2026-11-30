// Sekai.Streaming.AuthoringToolDeviceInfoMessage
namespace Sekai.Streaming;

class AuthoringToolDeviceInfoMessage
{
    public AuthoringToolDeviceInfoMessage()
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public bool SetDeviceInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.SystemInfo.deviceUniqueIdentifier;
        UnresolvedCall();
        _ = UnityEngine.SystemInfo.deviceName;
        UnresolvedCall();
        _ = UnityEngine.iOS.Device.generation;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();
        goto B7;
        goto B7;
        goto B7;
        goto B7;

    B7:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnityEngine.Debug.LogErrorFormat(/* … */);
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

}
