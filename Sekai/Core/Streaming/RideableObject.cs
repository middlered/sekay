// Sekai.Core.Streaming.RideableObject
namespace Sekai.Core.Streaming;

class RideableObject
{
    public RideableObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B13;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        goto B4;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void CaptureInitialIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        _ = Core.Streaming.RideableObject.DollyCart;
        if (w9 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    public CinemachineSmoothPath GetPath(string id)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x23 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Transform GetRidePoint(string id)
    {
        if (x20 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x23 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Streaming.RideableObjectRegistry.Unregister(/* … */);
        TailCall(Unresolved);
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.Streaming.RideableObjectRegistry.Register(/* … */);
        TailCall(Unresolved);
    }

    public void ResetToInitial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = Core.Streaming.RideableObject.DollyCart;
        if (w9 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        _ = Core.Streaming.RideableObject.DollyCart;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        return;

    B10:
        UnresolvedCall();
    }

    private void SetCartPosition(string pathId, CinemachinePathBase.PositionUnits units, float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        _ = Core.Streaming.RideableObject.DollyCart;
        if (w9 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Debug.LogWarning);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = Core.Streaming.RideableObject.DollyCart;
        if (w9 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        if (x22 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B11:
        if (x26 == 0) goto B23;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B18;
        // cmp x24, x8
        if (ArmCondition.LT) goto B11;

    B14:
        if (w8 == 0) goto B19;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B16:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B5;
        goto B4;

    B18:
        if (w8 != 0) goto B15;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B20:
        Core.Streaming.RideableObject.CaptureInitialIfNeeded(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        return;

    B23:
        UnresolvedCall();
    }

    public void SetDistancePosition(string pathId, float value)
    {
        TailCall(Sekai.Core.Streaming.RideableObject.SetCartPosition);
    }

    public void SetNormalizedPosition(string pathId, float value)
    {
        TailCall(Sekai.Core.Streaming.RideableObject.SetCartPosition);
    }

    private CinemachineDollyCart get_DollyCart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
