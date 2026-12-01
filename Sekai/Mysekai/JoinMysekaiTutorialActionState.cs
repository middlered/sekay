// Sekai.Mysekai.JoinMysekaiTutorialActionState
namespace Sekai.Mysekai;

class JoinMysekaiTutorialActionState
{
    public JoinMysekaiTutorialActionState()
    {
        TailCall(System.Object..ctor);
    }

    private void Finish(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        UnityEngine.AI.NavMeshAgent.set_updatePosition(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.PlayerAvatarView.PlayAnimation(/* … */);
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeState);

    B8:
        UnresolvedCall();
    }

    public UniTask JoinMysekaiEndAction(CancellationToken token)
    {
        // Async MoveNext: 1128 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask OnJoinMysekaiActionCore(CancellationToken token)
    {
        // Async MoveNext: 2700 bytes, 169 blocks, 66 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.JoinMysekaiTutorialActionState.Finish x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Hide x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ForceSetPosition x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 2712 bytes total.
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

    public UniTask OnJoinMysekaiPreAction(CancellationToken token)
    {
        // Async MoveNext: 1332 bytes, 84 blocks, 35 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1344 bytes total.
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

    private UniTask PlayJoinMysekaiAction(PlayerAvatarPresenter player, CancellationToken token)
    {
        // Async MoveNext: 1096 bytes, 66 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Show x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1108 bytes total.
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

    private UniTask StartMysekaiTransition(CancellationToken token)
    {
        // Async MoveNext: 1068 bytes, 59 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
