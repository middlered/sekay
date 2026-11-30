// Sekai.Core.VirtualLive.LockOnHitCollision
namespace Sekai.Core.VirtualLive;

class LockOnHitCollision
{
    public LockOnHitCollision()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnUpdateZoom(float rate)
    {
        TailCall(Sekai.Core.VirtualLive.LockOnHitCollision.UpdateSize);
    }

    public void SetBaseScale(float scale)
    {
        return;
    }

    public static LockOnHitCollision Setup(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x20 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.lossyScale;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B10;
        UnityEngine.SphereCollider.set_center(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.LockOnHitCollision.UpdateSize(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public void Update()
    {
        return;
    }

    private void UpdateSize(float zoomRate)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.SphereCollider.set_radius);

    B10:
        UnresolvedCall();
    }

    public CharacterModel get_CharacterModel()
    {
        return Result();
    }

    public SphereCollider get_SphereCollider()
    {
        return Result();
    }

    private void set_CharacterModel(CharacterModel value)
    {
        TailCall(Unresolved);
    }

    private void set_SphereCollider(SphereCollider value)
    {
        TailCall(Unresolved);
    }

}
