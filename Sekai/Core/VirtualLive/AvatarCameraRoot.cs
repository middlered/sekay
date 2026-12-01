// Sekai.Core.VirtualLive.AvatarCameraRoot
namespace Sekai.Core.VirtualLive;

class AvatarCameraRoot
{
    public AvatarCameraRoot()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    private void CalcTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_rotation);

    B11:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        return;
    }

    private void Update()
    {
        TailCall(Sekai.Core.VirtualLive.AvatarCameraRoot.CalcTransform);
    }

    public Vector3 get_DefaultPositionOffset()
    {
        return Result();
    }

    public Transform get_HeightRoot()
    {
        return Result();
    }

    public bool get_IsFollowHeight()
    {
        return Result();
    }

    public Transform get_Transform()
    {
        TailCall(UnityEngine.Component.get_transform);
    }

    private void set_DefaultPositionOffset(Vector3 value)
    {
        return;
    }

    public void set_HeightRoot(Transform value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        TailCall(Sekai.Core.VirtualLive.AvatarCameraRoot.CalcTransform);
    }

    public void set_IsFollowHeight(bool value)
    {
        return;
    }

}
