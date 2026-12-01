// Sekai.Mysekai.PlayerAvatarTalkState
namespace Sekai.Mysekai;

class PlayerAvatarTalkState
{
    public PlayerAvatarTalkState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B13;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B8;

    B13:
        if (x8 == 0) goto B8;
        TailCall(Sekai.Mysekai.PlayerAvatarView.PlayAnimation);

    B8:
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
