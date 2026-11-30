// Sekai.SuperVirtualLive.PlayerControllerBase
namespace Sekai.SuperVirtualLive;

class PlayerControllerBase
{
    protected PlayerControllerBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void BindUpdateProperty(RoomBase room)
    {
        // Generated implementations: 7, 996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B43;
        if (x24 == 0) goto B43;
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 != 0) goto B12;
        goto B35;

    B10:
        return;

    B11:

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 != 0) goto B17;
        goto B35;

    B16:

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 != 0) goto B22;
        goto B35;

    B21:

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 != 0) goto B27;
        goto B35;

    B26:

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 != 0) goto B32;
        goto B35;

    B31:

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 != 0) goto B37;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B41;
        UnresolvedCall();
        if (x0 != 0) goto B42;
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B43:
        UnresolvedCall();
    }

    public float CalcSpeedValue()
    {
        return Result();
    }

    protected void ChangeStatus(ActionStatus status)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);

    B13:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        CallIndirect(x9);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected virtual StateBehaviour EmoteState()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.StateBehaviour>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void InitializeStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    public void MoveFinish()
    {
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.ChangeStatus);
    }

    protected virtual StateBehaviour MoveState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.StateBehaviour>(/* … */);
        return Result();
    }

    public void MoveTo(Vector2 direction)
    {
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.ChangeStatus);
    }

    public void MoveTo(Vector3 targetPosition)
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.CalculatePath(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshPath.status;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B9;
        if (x0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshPath.status;
        // cmp w0, #2
        if (ArmCondition.NE) goto B10;

    B9:
        return;

    B10:
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.ChangeStatus);

    B11:
        UnresolvedCall();
    }

    protected virtual StateBehaviour PadMoveState()
    {
        // Generated implementations: 2, 1184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.StateBehaviour>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    protected virtual StateBehaviour ReadyState()
    {
        // Generated implementations: 2, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.StateBehaviour>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void ReleaseUpdateProperty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B12;
        if (x23 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public void SendTransformForce()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(CP.Realtime.NetworkTransformView.Warp);

    B3:
        UnresolvedCall();
    }

    public virtual void Setup(PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        CallIndirect(x9);
        if (x20 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public virtual void UpdateController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateMotionProperty(RoomBase room, MasterAvatarMotion motion)
    {
        return;
    }

}
