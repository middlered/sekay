// Sekai.Mysekai.PlayerAvatarExitMoveMyRoomState
namespace Sekai.Mysekai;

class PlayerAvatarExitMoveMyRoomState
{
    public PlayerAvatarExitMoveMyRoomState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    private UniTask DisableAvatar()
    {
        // Async MoveNext: 1196 bytes, 82 blocks, 34 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Avatar.AvatarBase.SetVisible x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: Sekai.Mysekai.PlayerAvatarExitMoveMyRoomState.PlayDoorSe x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private string GetAnimationName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public override void Initialize()
    {
        if (x0 == 0) goto B9;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void PlayDoorSe(float delay)
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B21;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B41;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B41:
        UnresolvedCall();
        goto B42;

    B9:

    B42:
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B19:
        CP.SystemUtility.DelayCall(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B38;

    B22:
        UnresolvedCall();
        goto B38;

    B23:
        UnresolvedCall();
        goto B38;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TailCall(CP.LogUtility.LogException);

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void UpdateState()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        // fcmp s8, s0
        if (ArmCondition.MI) goto B7;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Avatar.AvatarBase.SetVisible(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

}
