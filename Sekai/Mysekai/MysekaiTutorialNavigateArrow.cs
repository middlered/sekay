// Sekai.Mysekai.MysekaiTutorialNavigateArrow
namespace Sekai.Mysekai;

class MysekaiTutorialNavigateArrow
{
    public MysekaiTutorialNavigateArrow()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.Destroy);

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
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
