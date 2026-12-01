// Sekai.TweenTargetCanvasAlpha
namespace Sekai;

class TweenTargetCanvasAlpha
{
    public TweenTargetCanvasAlpha()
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
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B5:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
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
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void set_Color(Color value)
    {
        return;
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
