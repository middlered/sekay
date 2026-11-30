// Sekai.Mysekai.PlayerAvatarDeliveryState
namespace Sekai.Mysekai;

class PlayerAvatarDeliveryState
{
    public PlayerAvatarDeliveryState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
