// Sekai.Mysekai.EffectModel
namespace Sekai.Mysekai;

class EffectModel
{
    public EffectModel()
    {
        TailCall(System.Object..ctor);
    }

    public void Reset()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public EffectType get_EffectType()
    {
        return Result();
    }

    public bool get_InheritRotate()
    {
        return Result();
    }

    public Vector3 get_Offset()
    {
        return Result();
    }

    public Action<ManagedEffect> get_OnFinish()
    {
        return Result();
    }

    public Action<ManagedEffect> get_OnStop()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public Vector3 get_Rotate()
    {
        return Result();
    }

    public bool get_RotateFreezeX()
    {
        return Result();
    }

    public bool get_RotateFreezeY()
    {
        return Result();
    }

    public bool get_RotateFreezeZ()
    {
        return Result();
    }

    public Transform get_Transform()
    {
        return Result();
    }

    public int get_Val()
    {
        return Result();
    }

    public void set_EffectType(EffectType value)
    {
        return;
    }

    public void set_InheritRotate(bool value)
    {
        return;
    }

    public void set_Offset(Vector3 value)
    {
        return;
    }

    public void set_OnFinish(Action<ManagedEffect> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStop(Action<ManagedEffect> value)
    {
        TailCall(Unresolved);
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_Rotate(Vector3 value)
    {
        return;
    }

    public void set_RotateFreezeX(bool value)
    {
        return;
    }

    public void set_RotateFreezeY(bool value)
    {
        return;
    }

    public void set_RotateFreezeZ(bool value)
    {
        return;
    }

    public void set_Transform(Transform value)
    {
        TailCall(Unresolved);
    }

    public void set_Val(int value)
    {
        return;
    }

}
