// Sekai.CameraDecoration
namespace Sekai;

class CameraDecoration
{
    static CameraDecoration()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CameraDecoration()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        UnityEngine.Component.GetComponentInParent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Camera.fieldOfView;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Core.SekaiCameraAspect.CalculateInvertVerticalFov(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void Setup(Camera targetCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B16;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B16;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B16;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

    B16:
        UnresolvedCall();
    }

}
