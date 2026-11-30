// Sekai.Core.Streaming.LightRotationController
namespace Sekai.Core.Streaming;

class LightRotationController
{
    public LightRotationController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetNormalizedPan(float normalizedPanAngle)
    {
        TailCall(Sekai.Core.Streaming.LightRotationController.SetPanAngle);
    }

    public void SetNormalizedTilt(float normalizedTiltAngle)
    {
        TailCall(Sekai.Core.Streaming.LightRotationController.SetTiltAngle);
    }

    public void SetNormalizedZoom(float normalizedZoom)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        // fcmp s8, s1
        // fcmp s8, #0.0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        UnresolvedCall();
    }

    public void SetPanAngle(float panAngle)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localRotation);

    B9:
        UnresolvedCall();
    }

    public void SetTiltAngle(float tiltAngle)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.Transform.set_localRotation);

    B9:
        UnresolvedCall();
    }

}
