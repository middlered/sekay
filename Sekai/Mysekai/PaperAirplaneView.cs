// Sekai.Mysekai.PaperAirplaneView
namespace Sekai.Mysekai;

class PaperAirplaneView
{
    public PaperAirplaneView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask AppearAirplane(Vector3 endPosition, Action onTransformation)
    {
        // Async MoveNext: 1812 bytes, 110 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.SiteMapUtility.NotifyPaperAirplaneFlying x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x2
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x2
        // Async call: UnityEngine.Random.Range x1
        // Async call: UnityEngine.Transform.get_localRotation x2
        // Async call: UnityEngine.Transform.set_localRotation x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 1824 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Vector3 GetStartPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.right;
        return Result();

    B9:
        UnresolvedCall();
    }

    private void HideShadow()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SiteEnvironmentViewManager.SetTreasureShadowIntensity);

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public void OnPlayerCollisionEnter()
    {
        return;
    }

    public void OnPlayerCollisionExit()
    {
        return;
    }

    private void RotateToMoveDirection(Vector3 targetPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_rotation);

    B3:
        UnresolvedCall();
    }

    public void Setup(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        Mysekai.PaperAirplaneView.UpdatePaperAirplaneShadow(/* … */);
        TailCall(Sekai.Mysekai.PaperAirplaneView.RotateToMoveDirection);

    B5:
        return;
    }

    private void UpdatePaperAirplaneShadow()
    {
        if (x8 == 0) goto B4;
        Mysekai.SiteEnvironmentViewManager.SetTreasureShadowIntensity(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B4;
        TailCall(Sekai.Mysekai.SiteEnvironmentViewManager.SetTreasureShadowPosition);

    B4:
        UnresolvedCall();
    }

    public MysekaiCollisionType get_CollisionType()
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

    public MysekaiUniqueID get_UniqueId()
    {
        return Result();
    }

    private void set_UniqueId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
