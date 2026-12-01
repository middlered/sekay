// Sekai.Mysekai.MysekaiTutorialNavigateArrow
namespace Sekai.Mysekai;

class MysekaiTutorialNavigateArrow
{
    public MysekaiTutorialNavigateArrow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Setup(Transform targetTransform, float offsetY)
    {
        if (x1 == 0) goto B2;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public Transform get_TargetTransform()
    {
        return Result();
    }

    private void set_TargetTransform(Transform value)
    {
        TailCall(Unresolved);
    }

}
