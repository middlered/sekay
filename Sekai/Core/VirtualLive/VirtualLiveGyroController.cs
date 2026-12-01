// Sekai.Core.VirtualLive.VirtualLiveGyroController
namespace Sekai.Core.VirtualLive;

class VirtualLiveGyroController
{
    public VirtualLiveGyroController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(System.Object..ctor);
    }

    public Quaternion GetComplementedRotation()
    {
        return Result();
    }

    public Quaternion GetRawRotation()
    {
        TailCall(Sekai.Core.XR.SekaiXRManager.GetLocalRotation);
    }

    public Quaternion GetRotation()
    {
        return Result();
    }

    public void OnExit()
    {
        TailCall(Sekai.Core.XR.SekaiXRManager.Unload);
    }

    public void OnSwitch()
    {
        Core.XR.SekaiXRManager.Load(/* … */);
        Core.XR.SekaiXRManager.GetLocalRotation(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        return;
    }

    public void Recenter(bool isKeepRotationZ = false)
    {
        Core.XR.SekaiXRManager.GetLocalRotation(/* … */);
        if (w20 == 0) goto B2;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.Inverse(/* … */);
        return;

    B2:
        UnityEngine.Quaternion.Inverse(/* … */);
        return;
    }

    public void Update()
    {
        Core.XR.SekaiXRManager.GetLocalRotation(/* … */);
        UnityEngine.Quaternion.Lerp(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        _ = ApplicationLocalSettings.VirtualLiveGyro;
        if ((w0 & (1UL << 0)) != 0) goto B3;
        UnityEngine.Quaternion.Inverse(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}
