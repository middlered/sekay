// Sekai.TweenTargetUnityUI
namespace Sekai;

class TweenTargetUnityUI
{
    public TweenTargetUnityUI()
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
        return Result();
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
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.get_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public Vector3 get_LocalRotation()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.localRotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        TailCall(UnityEngine.Quaternion.Internal_MakePositive);

    B2:
        UnresolvedCall();
    }

    public Vector3 get_LocalScale()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.get_localScale);

    B5:
        UnresolvedCall();
    }

    public void set_Alpha(float value)
    {
        return;
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_LocalPosition(Vector3 value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition3D);

    B5:
        UnresolvedCall();
    }

    public void set_LocalRotation(Vector3 value)
    {
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localRotation);

    B2:
        UnresolvedCall();
    }

    public void set_LocalScale(Vector3 value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localScale);

    B5:
        UnresolvedCall();
    }

}
