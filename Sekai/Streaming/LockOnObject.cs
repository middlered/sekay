// Sekai.Streaming.LockOnObject
namespace Sekai.Streaming;

class LockOnObject
{
    public LockOnObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B7:
        if (w8 == 0) goto B22;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B24;
        // cmp w12, w10
        if (ArmCondition.HS) goto B26;
        // cmp w12, w10
        if (ArmCondition.LO) goto B27;

    B18:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B25;
        goto B28;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B25:
        return;

    B26:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B18;

    B27:
        UnresolvedCall();
        if (x8 != 0) goto B25;

    B28:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B30:
        if (w8 == 0) goto B37;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B12;
        goto B11;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B39:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B7;
        Core.VirtualLive.GyroCamera.EndLockOn(/* … */);

    B7:
        return;
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        Core.VirtualLive.GyroCamera.StartLockOn(/* … */);

    B7:

    B8:
        return;
    }

}
