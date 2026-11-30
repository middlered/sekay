// Sekai.Mysekai.PlayerAvatarEmoteState
namespace Sekai.Mysekai;

class PlayerAvatarEmoteState
{
    public PlayerAvatarEmoteState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if (x0 == 0) goto B2;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        _ = UnityEngine.Time.deltaTime;
        return;
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
