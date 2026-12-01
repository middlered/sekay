// Sekai.Core.Streaming.OtherPlayerActionController
namespace Sekai.Core.Streaming;

class OtherPlayerActionController
{
    public OtherPlayerActionController()
    {
        TailCall(System.Object..ctor);
    }

    public void OnReceiveItem(string userId, int itemId, Vector3 target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        UnresolvedCall();
        if (x0 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        // cmp w11, w10
        if (ArmCondition.LO) goto B27;
        // cmp x9, x8
        if (ArmCondition.NE) goto B27;
        SuperVirtualLive.PlayerManager.TryGetPlayer(/* … */);
        if (w0 == 0) goto B27;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerItem;
        if (w0 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.forward;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Core.Streaming.ResourceAdapter.UseOtherPlayerItem(/* … */);

    B27:
        return;

    B23:
        UnresolvedCall();
    }

    public void OnReceiveLiveStamp(string userId, int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerStamp;
        if (w0 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        SuperVirtualLive.PlayerManager.TryGetPlayer(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B24;
        if (x9 == 0) goto B19;
        // cmp w13, w12
        if (ArmCondition.HS) goto B20;

    B19:
        goto B21;

    B20:
        // cmp x11, x10

    B21:
        if (x0 == 0) goto B24;
        Core.Streaming.ResourceAdapter.SpawnOtherPlayerStamp(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnReceiveLiveStamp(string userId, string stampName, int balloonId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerStamp;
        if (w0 == 0) goto B23;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        // cmp w11, w10
        if (ArmCondition.LO) goto B23;
        // cmp x9, x8
        if (ArmCondition.NE) goto B23;
        SuperVirtualLive.PlayerManager.TryGetPlayer(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B24;
        if (x9 == 0) goto B24;
        if (x9 == 0) goto B19;
        // cmp w13, w12
        if (ArmCondition.HS) goto B20;

    B19:
        goto B21;

    B20:
        // cmp x11, x10

    B21:
        if (x0 == 0) goto B24;
        Core.Streaming.ResourceAdapter.SpawnOtherPlayerStamp(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnReceiveMessageItem(string userId, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerMessage;
        if (w0 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        SuperVirtualLive.PlayerManager.TryGetPlayer(/* … */);
        if (w0 == 0) goto B15;
        if (w25 == 0) goto B17;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B15;
        Core.Streaming.StreamingLiveCheerMessageCanvas.SpawnOtherPlayerMessage(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void OnReceiveOtherRoomMessageItem(string userId, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomMessage;
        if (w0 == 0) goto B8;
        if (w25 == 0) goto B10;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B8;
        Core.Streaming.StreamingLiveCheerMessageCanvas.SpawnOtherPlayerMessage(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnReceivePenlightColor(int colorId, int typeId, int groupShareUserCount)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.ResourceAdapter.SetMcPenlightColor);

    B3:
        UnresolvedCall();
    }

    public void OnReceivePenlightTalkStamp(string userId, int colorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B23;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerStamp;
        if (w0 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B19;
        // cmp x9, x8
        if (ArmCondition.NE) goto B19;
        SuperVirtualLive.PlayerManager.TryGetPlayer(/* … */);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x9 == 0) goto B18;
        // cmp w13, w12
        if (ArmCondition.HS) goto B20;

    B18:
        goto B21;

    B19:
        return;

    B20:
        // cmp x11, x10

    B21:
        if (x0 == 0) goto B23;
        Core.Streaming.ResourceAdapter.SpawnOtherPlayerPenlightTalkStamp(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    public void OnRecvOtherRoomAction(string userName, string userId, ActionParam action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w8, #5
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B25;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerStamp;
        if (w0 == 0) goto B22;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x9 == 0) goto B14;
        // cmp w13, w12
        if (ArmCondition.HS) goto B23;

    B14:
        if (x0 != 0) goto B24;
        goto B25;

    B16:
        if (x0 == 0) goto B25;
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomItem;
        if (w0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(Sekai.Core.Streaming.ResourceAdapter.UseRandomOtherPlayerItem);

    B22:
        return;

    B23:
        // cmp x11, x10
        if (x0 == 0) goto B25;

    B24:
        TailCall(Sekai.Core.Streaming.ResourceAdapter.SpawnRandomOtherPlayerStamp);

    B25:
        UnresolvedCall();
    }

    public void OnRecvPenlightTalkAggregationResult(PenlightTalkAggregationResult result)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.ResourceAdapter.SetPenlightTalkAggregationResult);

    B3:
        UnresolvedCall();
    }

    public void Setup(StreamingLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        TailCall(Unresolved);
    }

    private bool TryGetPlayerView(string userId, out PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return Result();

    B7:
        TailCall(Sekai.SuperVirtualLive.PlayerManager.TryGetPlayer);

    B8:
        UnresolvedCall();
    }

}
