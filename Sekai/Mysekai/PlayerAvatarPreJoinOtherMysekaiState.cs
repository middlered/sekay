// Sekai.Mysekai.PlayerAvatarPreJoinOtherMysekaiState
namespace Sekai.Mysekai;

class PlayerAvatarPreJoinOtherMysekaiState
{
    public PlayerAvatarPreJoinOtherMysekaiState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B3:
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
