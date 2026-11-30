// Sekai.Mysekai.PlayerAvatarDeliveryHonorRewardState
namespace Sekai.Mysekai;

class PlayerAvatarDeliveryHonorRewardState
{
    public PlayerAvatarDeliveryHonorRewardState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        TailCall(Sekai.Mysekai.PlayerAvatarDeliveryHonorRewardState.EndAnimation);
    }

    private void EndAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.PlayerAvatarView.ClearStepItemObject(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = Mysekai.FieldCamera.PrevState;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.FieldCamera.ChangeState(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.FieldCamera.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = Mysekai.FieldCamera.Forward;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x20 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLookAt(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B18;
        System.String.Concat(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.PlayerAvatarDeliveryHonorRewardState.StartAnimation);

    B18:
        UnresolvedCall();
    }

    private void StartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        Mysekai.PlayerAvatarView.UpdateStepItemObject(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.PlayerAvatarItemTimelineView.Setup(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        return;
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
