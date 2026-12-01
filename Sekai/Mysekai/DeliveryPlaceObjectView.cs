// Sekai.Mysekai.DeliveryPlaceObjectView
namespace Sekai.Mysekai;

class DeliveryPlaceObjectView
{
    public DeliveryPlaceObjectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Playables.PlayableDirector.add_paused(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.add_stopped);

    B5:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Playables.PlayableDirector.state;
        if (w0 == 0) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Playables.PlayableDirector.Evaluate);

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Playables.PlayableDirector.remove_paused(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.remove_stopped);

    B5:
        UnresolvedCall();
    }

    private void OnPaused(PlayableDirector _)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x19 == 0) goto B5;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B3:
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B5:
        UnresolvedCall();
    }

    private void OnStopped(PlayableDirector _)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x19 == 0) goto B5;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B3:
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B5:
        UnresolvedCall();
    }

    public UniTask PlayAnimation()
    {
        // Async MoveNext: 1140 bytes, 71 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Playables.PlayableDirector.Pause x1
        // Async call: UnityEngine.Playables.PlayableDirector.Play x1
        // Generated implementations: 3, 1236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetView()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.Pause);

    B5:
        UnresolvedCall();
    }

    private void SetAnimationStopTime()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x19 == 0) goto B5;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B3:
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B5:
        UnresolvedCall();
    }

    public float get_DeliveryAnimationRadius()
    {
        return Result();
    }

}
