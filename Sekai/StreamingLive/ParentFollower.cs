// Sekai.StreamingLive.ParentFollower
namespace Sekai.StreamingLive;

class ParentFollower
{
    public ParentFollower()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetFollowInfos(List<ParentFollowInfo> followInfos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        goto B9;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        StreamingLive.ParentFollowInfo.GetFollowTransform(/* … */);
        UnityEngine.Quaternion.Slerp(/* … */);
        goto B11;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Quaternion.Slerp(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x0 == 0) goto B36;
        // fcmp s3, s4
        // fcmp s3, #0.0
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Quaternion.Slerp(/* … */);
        if (x20 == 0) goto B36;
        goto B56;

    B30:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;

    B56:
        UnityEngine.Transform.set_rotation(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<ParentFollowInfo> get_FollowInfos()
    {
        return Result();
    }

    public Vector3 get_InitialPosition()
    {
        return Result();
    }

    public Quaternion get_InitialRotation()
    {
        return Result();
    }

    public bool get_IsActiveFollow()
    {
        return Result();
    }

    public float get_TotalWeight()
    {
        return Result();
    }

    private void set_FollowInfos(List<ParentFollowInfo> value)
    {
        TailCall(Unresolved);
    }

    public void set_InitialPosition(Vector3 value)
    {
        return;
    }

    public void set_InitialRotation(Quaternion value)
    {
        return;
    }

    public void set_IsActiveFollow(bool value)
    {
        return;
    }

    public void set_TotalWeight(float value)
    {
        return;
    }

}
