// Sekai.CameraFOVUpdater
namespace Sekai;

class CameraFOVUpdater
{
    public CameraFOVUpdater()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UnityEngine.Camera.fieldOfView;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Core.SekaiCameraAspect.CalculateVerticalFov(/* … */);
        TailCall(UnityEngine.Camera.set_fieldOfView);

    B6:
        UnresolvedCall();
    }

    private void UpdateFOVSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UnityEngine.Camera.fieldOfView;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Core.SekaiCameraAspect.CalculateVerticalFov(/* … */);
        TailCall(UnityEngine.Camera.set_fieldOfView);

    B6:
        UnresolvedCall();
    }

}
