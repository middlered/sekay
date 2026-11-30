// Sekai.Mysekai.PlayerAvatarEditState
namespace Sekai.Mysekai;

class PlayerAvatarEditState
{
    public PlayerAvatarEditState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
        return;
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
