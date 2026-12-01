// Sekai.MultiplayCore
namespace Sekai;

class MultiplayCore
{
    public MultiplayCore()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(CP.Realtime.MultiplayCore<object>..ctor);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(CP.Realtime.MultiplayCore<object>..ctor);
    }

    private void Authentication(MultiplayCore.ServerType serverType = (MultiplayCore.ServerType)1)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<GetUserDiarkisAuth>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B4;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void Connect(MultiplayCore.ServerType serverType, Action<bool> callback, int clientTimeout = 60000)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, #0
        UnresolvedCall();
        CP.Realtime.MultiplayCore<object>.Initialize(/* … */);
        MultiplayCore.Authentication(/* … */);
        return;
    }

    public string CreateMatchingId(string matchingIdName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B6;

    B3:
        TailCall(System.String.Format);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private Udp CreateUdp(int sendInterval = 200, int echoInterval = 5000, uint cmdVer = 2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CP.Realtime.Udp>(/* … */);
        return Result();
    }

    private void OnFinishAuthentication(MultiplayCore.ServerType serverType, APICore<EmptyRequest, UserDiarkisAuthResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0x1d
        if (ArmCondition.NE) goto B7;
        RankMatchUtility.UpdateLocalCachePenaltyReport(/* … */);
        _ = RankLive.Realtime.RankMatchRoomMatchingController.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.RankLive.Realtime.RankMatchRoomMatchingController.DestroySelf);

    B7:
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MultiplayCore.SetupProtocol(/* … */);
        if (x8 == 0) goto B20;
        goto B13;

    B11:
        if (x8 == 0) goto B20;

    B13:
        CallIndirect(x9);

    B20:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.Realtime.MultiplayCore<object>.OnInitialize);
    }

    public UniTask<bool> ReadyConnection()
    {
        // Async MoveNext: 1048 bytes, 55 blocks, 21 conditional branches.
        // Async call: CP.Realtime.MultiplayCore<object>.get_IsConnected x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 3, 1236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected void SetupProtocol(MultiplayCore.ServerType serverType, UserDiarkisAuthResponse info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B108:
        if ((w8 & (1UL << 0)) != 0) goto B128;
        if (x20 == 0) goto B129;
        _ = UserDiarkisAuthResponse.IsValidUDP;
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<CP.Realtime.Udp>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        Diarkis.Udp.SetEchoTimeout(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        if (x23 == 0) goto B47;
        Diarkis.Udp.SetEncryptionKeys(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Udp.ResponseHandler>(/* … */);
        if (x23 == 0) goto B48;
        Diarkis.Udp.add_OnResponse(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Udp.PushHandler>(/* … */);
        if (x23 == 0) goto B49;
        Diarkis.Udp.add_OnPush(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Udp.ExceptionHandler>(/* … */);
        if (x23 == 0) goto B50;
        Diarkis.Udp.add_OnException(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Udp.ConnectHandler>(/* … */);
        if (x23 == 0) goto B51;
        Diarkis.Udp.add_OnConnect(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Udp.DisconnectHandler>(/* … */);
        if (x23 == 0) goto B52;
        Diarkis.Udp.add_OnDisconnect(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Udp.OfflineHandler>(/* … */);
        if (x23 == 0) goto B53;
        Diarkis.Udp.add_OnOffline(/* … */);
        if (x0 == 0) goto B54;
        Diarkis.Udp.ConnectDualMode(/* … */);
        UnresolvedCall();
        // cmp w21, #2
        if (ArmCondition.NE) goto B120;
        _ = ClientConfig.CheerfulCarnival.CheerfulUdpOptionsEnabled;
        goto B121;

    B18:
        _ = UserDiarkisAuthResponse.IsValidTCP;
        if ((w0 & (1UL << 0)) == 0) goto B31;
        UnresolvedCall();
        CallConstructor<CP.Realtime.Tcp>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        CP.Realtime.MultiplayCore<object>.ConvertHexToBytes(/* … */);
        if (x22 == 0) goto B56;
        Diarkis.Tcp.SetEncryptionKeys(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Tcp.ResponseHandler>(/* … */);
        if (x22 == 0) goto B57;
        Diarkis.Tcp.add_OnResponse(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Tcp.PushHandler>(/* … */);
        if (x22 == 0) goto B58;
        Diarkis.Tcp.add_OnPush(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Tcp.ExceptionHandler>(/* … */);
        if (x22 == 0) goto B59;
        Diarkis.Tcp.add_OnException(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Tcp.ConnectHandler>(/* … */);
        if (x22 == 0) goto B60;
        Diarkis.Tcp.add_OnConnect(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Tcp.DisconnectHandler>(/* … */);
        if (x22 == 0) goto B61;
        Diarkis.Tcp.add_OnDisconnect(/* … */);
        UnresolvedCall();
        CallConstructor<Diarkis.Tcp.OfflineHandler>(/* … */);
        if (x22 == 0) goto B62;
        Diarkis.Tcp.add_OnOffline(/* … */);
        if (x0 == 0) goto B63;
        Diarkis.Tcp.ConnectDualMode(/* … */);
        UnresolvedCall();
        goto B127;

    B31:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B120:

    B121:
        if (x20 == 0) goto B44;
        Diarkis.Udp.EnableGracefulDisconnect(/* … */);
        // cmp w21, #2
        if (ArmCondition.NE) goto B124;
        _ = ClientConfig.CheerfulCarnival.CheerfulUdpOptionsEnabled;
        goto B125;

    B124:

    B125:
        if (x20 == 0) goto B44;
        Diarkis.Udp.EnableSplitPacketLegacyCode(/* … */);

    B127:
        CP.Realtime.MultiplayCore<object>.SetupCommon(/* … */);
        CP.Realtime.MultiplayCore<object>.SetupRoom(/* … */);
        CP.Realtime.MultiplayCore<object>.SetupGroup(/* … */);

    B128:
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogErrorNoPrefix(/* … */);
        if (x8 == 0) goto B128;
        CallIndirect(x9);
        goto B128;

    B129:
        UnresolvedCall();
        goto B106;

    B44:
        UnresolvedCall();
        goto B106;

    B45:
        UnresolvedCall();
        goto B106;

    B46:
        UnresolvedCall();
        goto B106;

    B47:
        UnresolvedCall();
        goto B106;

    B48:
        UnresolvedCall();
        goto B106;

    B49:
        UnresolvedCall();
        goto B106;

    B50:
        UnresolvedCall();
        goto B106;

    B51:
        UnresolvedCall();
        goto B106;

    B52:
        UnresolvedCall();
        goto B106;

    B53:
        UnresolvedCall();
        goto B106;

    B54:
        UnresolvedCall();
        goto B106;

    B55:
        UnresolvedCall();
        goto B106;

    B56:
        UnresolvedCall();
        goto B106;

    B57:
        UnresolvedCall();
        goto B106;

    B58:
        UnresolvedCall();
        goto B106;

    B59:
        UnresolvedCall();
        goto B106;

    B60:
        UnresolvedCall();
        goto B106;

    B61:
        UnresolvedCall();
        goto B106;

    B62:
        UnresolvedCall();
        goto B106;

    B63:
        UnresolvedCall();
        goto B106;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;
        goto B99;

    B99:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        CP.LogUtility.LogException(/* … */);
        if (x8 == 0) goto B128;
        CallIndirect(x9);
        goto B128;

    B105:
        UnresolvedCall();
        UnresolvedCall();

    B106:
        UnresolvedCall();

    B107:
        UnresolvedCall();
        UnresolvedCall();
    }

    public string get_Host()
    {
        return Result();
    }

    public int get_Port()
    {
        return Result();
    }

    private void set_Host(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Port(int value)
    {
        return;
    }

}
