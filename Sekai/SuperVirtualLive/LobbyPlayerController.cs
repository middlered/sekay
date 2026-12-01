// Sekai.SuperVirtualLive.LobbyPlayerController
namespace Sekai.SuperVirtualLive;

class LobbyPlayerController
{
    public LobbyPlayerController(LobbyControllerBase controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private void ChangeBGMAisac(string targetAisac)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void CheckEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        Multiplay.VirtualLiveLobbyEnterArea.JudgeEnterArea(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B7;

    B6:

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B16:
        return;

    B32:
        SuperVirtualLive.PlayerControllerBase.ChangeStatus(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        return;

    B21:
        UnresolvedCall();
    }

    private void CheckSongArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B16;
        SuperVirtualLive.LobbyFieldView.JudgeSongAreaEnter(/* … */);
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerController.ChangeBGMAisac);

    B20:

    B11:
        return;

    B13:
        if (w8 == 0) goto B11;
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerController.ChangeBGMAisac);

    B16:
        UnresolvedCall();
    }

    private bool IsAvailableSpeed()
    {
        // fcmp s0, s1
        return Result();
    }

    private bool IsBanMoveMotion()
    {
        if (x8 == 0) goto B11;
        if ((w9 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        if (x0 == 0) goto B16;
        TailCall(DG.Tweening.TweenExtensions.IsPlaying);

    B16:
        return Result();

    B11:
        UnresolvedCall();
    }

    protected override StateBehaviour MoveState()
    {
        // Generated implementations: 2, 2604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.StateBehaviour>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private void OnChangeArea(NavigationPropertyConst.AreaType area)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #5
        if (ArmCondition.HI) goto B4;
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerController.ChangeBGMAisac);

    B4:
        return;
    }

    protected override StateBehaviour PadMoveState()
    {
        // Generated implementations: 2, 1864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B5;
        UnresolvedCall();
        SuperVirtualLive.PlayerControllerBase.PadMoveState(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ReadyForLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        if (x20 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B53;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B53:
        if (x20 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B22;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B22:
        if (x0 == 0) goto B37;
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if ((w0 & (1UL << 0)) != 0) goto B60;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B30;
        // cmp x21, x8
        if (ArmCondition.NE) goto B31;

    B60:
        return;

    B30:
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.EQ) goto B60;

    B31:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x19 == 0) goto B37;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        return;

    B37:
        UnresolvedCall();
    }

    protected override StateBehaviour ReadyState()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        SuperVirtualLive.PlayerControllerBase.ReadyState(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void SendChat(string message)
    {
        if (x0 == 0) goto B5;
        _ = SuperVirtualLive.LobbyControllerBase.LobbyRoomBase;
        if (x0 == 0) goto B5;
        SuperVirtualLive.LobbyRoomBase.SendChat(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD.ShowChatBalloon);

    B5:
        UnresolvedCall();
    }

    public void SetEmote(int actionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.ChangeStatus);

    B7:
        UnresolvedCall();
    }

    public override void Setup(PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        SuperVirtualLive.PlayerControllerBase.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B10;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);
        if (x8 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        SuperVirtualLive.PlayerView.UpdateArea(/* … */);
        SuperVirtualLive.PlayerView.UpdateBench(/* … */);
        SuperVirtualLive.PlayerView.UpdateSwing(/* … */);
        SuperVirtualLive.PlayerView.UpdateSlide(/* … */);
        SuperVirtualLive.PlayerView.UpdateFloat(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerController.CheckSongArea);

    B10:
        UnresolvedCall();
    }

    private void UpdateBGMAisac(string targetAisac, Dictionary<string, float> startBGMAisacDict, float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        // fcmp s8, s0
        // fcmp s8, #0.0
        // cmp w8, #1
        if (x19 == 0) goto B12;
        if (ArmCondition.LT) goto B13;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Equality(/* … */);
        if (x24 == 0) goto B14;
        // cmp w0, #0
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B14;
        SoundManager.UpdateVirtualLiveAisacBgm(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B7;
        goto B13;

    B12:
        if (ArmCondition.GE) goto B14;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void UseStamp(int stampId)
    {
        if (x0 == 0) goto B5;
        _ = SuperVirtualLive.LobbyControllerBase.LobbyRoomBase;
        if (x0 == 0) goto B5;
        SuperVirtualLive.LobbyRoomBase.SendStamp(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Multiplay.ScreenLayerVirtualLiveLobbyHUD.ShowStamp);

    B5:
        UnresolvedCall();
    }

    public PlayerPropertyConst.LobbyStatus get_CurrentLobbyStatus()
    {
        return Result();
    }

    public void set_CurrentLobbyStatus(PlayerPropertyConst.LobbyStatus value)
    {
        return;
    }

}
