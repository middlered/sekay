// Sekai.StreamingLive.ParentFollowInfo
namespace Sekai.StreamingLive;

class ParentFollowInfo
{
    public ParentFollowInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.Object..ctor);
    }

    public ValueTuple<Vector3, Quaternion, Quaternion, float> GetFollowTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B14;

    B10:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.rotation;

    B14:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public Transform get_ParentTransform()
    {
        return Result();
    }

    public Vector3 get_PositionOffset()
    {
        return Result();
    }

    public Quaternion get_RotationOffset()
    {
        return Result();
    }

    public float get_Weight()
    {
        return Result();
    }

    public void set_ParentTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    public void set_PositionOffset(Vector3 value)
    {
        return;
    }

    public void set_RotationOffset(Quaternion value)
    {
        return;
    }

    public void set_Weight(float value)
    {
        return;
    }

}
