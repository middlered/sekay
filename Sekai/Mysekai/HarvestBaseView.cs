// Sekai.Mysekai.HarvestBaseView
namespace Sekai.Mysekai;

class HarvestBaseView
{
    protected HarvestBaseView()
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

    public void DamageAnimation()
    {
        _ = UnityEngine.Component.transform;
        TailCall(DG.Tweening.ShortcutExtensions.DOPunchPosition);
    }

    public virtual void Dispose()
    {
        return;
    }

    private void OnDestroy()
    {
        return;
    }

    public void OnPlayerCollisionEnter()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnPlayerCollisionExit()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void RemoveCollisionObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.AddRemoveTarget);

    B4:
        UnresolvedCall();
    }

    public void SetPosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

    public virtual void SetRendererActive(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B18;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetRotation(Quaternion rotation)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_rotation);

    B2:
        UnresolvedCall();
    }

    public virtual void Setup(MysekaiUniqueID uid, bool isRareFixture, Action<ICollisionObject> onPlayerCollisionEnterFunction, Action<ICollisionObject> onPlayerCollisionExitFunction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.ObjectCollisionManager.RegisterTarget(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B6;
        UnityEngine.Transform.set_rotation(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B6:
        UnresolvedCall();
    }

    private protected void SetupScaleRandom()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        _ = ClientConfig.Mysekai.HarvestObjectScaleMin;
        _ = ClientConfig.Mysekai.HarvestObjectScaneMax;
        UnityEngine.Random.Range(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B9;
        goto B12;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x0 == 0) goto B13;
        _ = UnityEngine.AI.NavMeshObstacle.radius;
        if (x0 == 0) goto B13;
        UnityEngine.AI.NavMeshObstacle.set_radius(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public MysekaiCollisionType get_CollisionType()
    {
        return Result();
    }

    public bool get_IsRareFixture()
    {
        return Result();
    }

    public Vector3 get_LocalPosition()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_localPosition);

    B2:
        UnresolvedCall();
    }

    public MysekaiSiteHarvestFixtureType get_MysekaiSiteHarvestFixtureType()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public float get_Radius()
    {
        return Result();
    }

    public Quaternion get_Rotation()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_rotation);

    B2:
        UnresolvedCall();
    }

    public MysekaiUniqueID get_UniqueId()
    {
        return Result();
    }

    public void set_CollisionType(MysekaiCollisionType value)
    {
        return;
    }

    private void set_IsRareFixture(bool value)
    {
        return;
    }

    public void set_MysekaiSiteHarvestFixtureType(MysekaiSiteHarvestFixtureType value)
    {
        return;
    }

    public void set_Radius(float value)
    {
        return;
    }

    private void set_UniqueId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
