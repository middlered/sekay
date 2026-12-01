// Sekai.Mysekai.FieldCameraModel
namespace Sekai.Mysekai;

class FieldCameraModel
{
    public FieldCameraModel(CameraSetting setting, CameraParam cameraParam)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CriWare.CriAtomEx3dListener>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public FieldCameraModel(FieldCameraModel other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void UpdateListenerPosition(Vector3 position, Vector3 forward, Vector3 up)
    {
        if (x0 == 0) goto B4;
        CriWare.CriAtomEx3dListener.SetPosition(/* … */);
        if (x0 == 0) goto B4;
        CriWare.CriAtomEx3dListener.SetOrientation(/* … */);
        if (x0 == 0) goto B4;
        TailCall(CriWare.CriAtomEx3dListener.Update);

    B4:
        UnresolvedCall();
    }

    public CameraParam get_CameraParam()
    {
        return Result();
    }

    public float get_Distance()
    {
        return Result();
    }

    public float get_FOV()
    {
        return Result();
    }

    public CriAtomEx3dListener get_Listener()
    {
        return Result();
    }

    public Vector3 get_LookAt()
    {
        return Result();
    }

    public Bounds get_LookAtBounds()
    {
        return Result();
    }

    public float get_MaxDistance()
    {
        return Result();
    }

    public Bounds get_MaxLookAtBounds()
    {
        return Result();
    }

    public float get_MaxPitch()
    {
        return Result();
    }

    public float get_MinDistance()
    {
        return Result();
    }

    public float get_MinPitch()
    {
        return Result();
    }

    public Vector3 get_Offset()
    {
        return Result();
    }

    public float get_Pitch()
    {
        return Result();
    }

    public float get_RotSensitivity()
    {
        return Result();
    }

    public float get_Yaw()
    {
        return Result();
    }

    public void set_CameraParam(CameraParam value)
    {
        TailCall(Unresolved);
    }

    public void set_Distance(float value)
    {
        return;
    }

    public void set_FOV(float value)
    {
        return;
    }

    public void set_Listener(CriAtomEx3dListener value)
    {
        TailCall(Unresolved);
    }

    public void set_LookAt(Vector3 value)
    {
        return;
    }

    public void set_LookAtBounds(Bounds value)
    {
        return;
    }

    public void set_MaxDistance(float value)
    {
        return;
    }

    public void set_MaxLookAtBounds(Bounds value)
    {
        return;
    }

    public void set_MaxPitch(float value)
    {
        return;
    }

    public void set_MinDistance(float value)
    {
        return;
    }

    public void set_MinPitch(float value)
    {
        return;
    }

    public void set_Offset(Vector3 value)
    {
        return;
    }

    public void set_Pitch(float value)
    {
        return;
    }

    private void set_RotSensitivity(float value)
    {
        return;
    }

    public void set_Yaw(float value)
    {
        return;
    }

}
