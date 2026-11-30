// Sekai.Ik.LookAtEyeBase
namespace Sekai.Ik;

class LookAtEyeBase
{
    public LookAtEyeBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void EndLookAt(float speedLate = 1, float addTime = 0)
    {
        return;
    }

    public virtual void StartLookAt(WeakReference<GameObject> gameObject, Vector3 targetPositionOffset, float speedLate = 1, bool isContinue = false, float addTime = 0)
    {
        return;
    }

    public virtual Vector2 get_EyeAngleLimit()
    {
        return Result();
    }

    public virtual Vector2 get_EyeAngleRate()
    {
        return Result();
    }

    public virtual bool get_EyeMoveEnabled()
    {
        return Result();
    }

    public virtual Quaternion get_EyeUvLimit()
    {
        return Result();
    }

    public virtual bool get_IsLookStart()
    {
        return Result();
    }

    public virtual float get_LookSpeedRate()
    {
        return Result();
    }

    public virtual void set_EyeAngleLimit(Vector2 value)
    {
        return;
    }

    public virtual void set_EyeAngleRate(Vector2 value)
    {
        return;
    }

    public virtual void set_EyeMoveEnabled(bool value)
    {
        return;
    }

    public virtual void set_EyeUvLimit(Quaternion value)
    {
        return;
    }

    public virtual void set_IsLookStart(bool value)
    {
        return;
    }

    public virtual void set_LookSpeedRate(float value)
    {
        return;
    }

}
