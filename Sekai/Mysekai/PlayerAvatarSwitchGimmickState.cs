// Sekai.Mysekai.PlayerAvatarSwitchGimmickState
namespace Sekai.Mysekai;

class PlayerAvatarSwitchGimmickState
{
    public PlayerAvatarSwitchGimmickState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.PlayerAvatarView.SetNavMeshAgentActive(/* … */);
        if (x19 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    private void LookAt()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_rotation);

    B10:
        UnresolvedCall();
    }

    private void PlayGimmickFixtureSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureHandleType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        _ = Mysekai.FixtureController.GlobalPosition;
        if (x19 == 0) goto B12;
        TailCall(Sekai.SoundManager.Play3DSE);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // fcmp s8, s0
        if (ArmCondition.MI) goto B23;

    B22:
        Mysekai.PlayerAvatarSwitchGimmickState.LookAt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.PL) goto B22;

    B23:
        _ = UnityEngine.Time.deltaTime;
        Mysekai.PlayerAvatarSwitchGimmickState.LookAt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B6:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B9;
        Mysekai.PlayerAvatarSwitchGimmickState.PlayGimmickFixtureSE(/* … */);

    B8:

    B9:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B11;
        return;

    B11:
        if (x0 == 0) goto B21;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B25;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B16;

    B25:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B26:
        TailJumpIndirect(x3);

    B21:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
