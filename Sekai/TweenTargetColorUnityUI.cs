// Sekai.TweenTargetColorUnityUI
namespace Sekai;

class TweenTargetColorUnityUI
{
    public TweenTargetColorUnityUI()
    {
        TailCall(System.Object..ctor);
    }

    public void Initialize(GameObject targetObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public float get_Alpha()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public bool get_IsExist()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public Vector3 get_LocalPosition()
    {
        return Result();
    }

    public Vector3 get_LocalRotation()
    {
        return Result();
    }

    public Vector3 get_LocalScale()
    {
        return Result();
    }

    public void set_Alpha(float value)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public void set_Color(Color value)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public void set_LocalPosition(Vector3 value)
    {
        return;
    }

    public void set_LocalRotation(Vector3 value)
    {
        return;
    }

    public void set_LocalScale(Vector3 value)
    {
        return;
    }

}
