// Sekai.StreamingLive.NoticeGroup
namespace Sekai.StreamingLive;

class NoticeGroup
{
    public NoticeGroup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(CP.Realtime.Group..ctor);
    }

    private void ClearAnnounce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void ClearMessageListener()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void ClearStatuses()
    {
        StreamingLive.NoticeGroup.ClearAnnounce(/* … */);
        return;
    }

    private void ConnectAfterProcess(NoticeGroup.ConnectionStep step)
    {
        return;
    }

    public void Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        if (x21 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        return;

    B11:
        UnresolvedCall();
    }

    public void Exit()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StreamingLive.NoticeGroup.ClearAnnounce(/* … */);
        return;
    }

    private void FailedConnectionStep()
    {
        return;
    }

    private NoticeGroup.StageState GetLastOpenState(NoticeGroup.StageState notFoundState)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B60;
        if (x20 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);

    B20:
        if (x20 == 0) goto B54;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B55;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x8 == 0) goto B58;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x21 != 0) goto B45;
        goto B52;

    B42:
        if (x21 != 0) goto B45;
        goto B52;

    B44:
        if (x21 == 0) goto B52;

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);

    B52:
        if (x20 != 0) goto B61;

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B59;

    B55:
        UnresolvedCall();
        goto B59;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B45;
        goto B52;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Realtime.Group.Initialize(/* … */);
        UnresolvedCall();
        _ = ClientConfig.StreamingLive.NoticeGroupSyncInterval;
        // fcmp s0, #0.0
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StreamingLive.NoticeGroup.ClearAnnounce(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Group.GroupMessageReceiverHandler>(/* … */);
        CP.Realtime.Group.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Group.GroupMessageReceiverHandler>(/* … */);
        CP.Realtime.Group.RegisterMessageReceiver(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Realtime.Group.GroupMessageReceiverHandler>(/* … */);
        CP.Realtime.Group.RegisterMessageReceiver(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void InvokeAdmissionLimit(uint no, NoticeGroup.AdmissionType type)
    {
        // cmp w8, w2
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    private void InvokeAnnouce(uint no, NoticeGroup.MessageType messageType, OperationNoticeAnnouceData announceData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        // ccmp w24, w23, #0, ne
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void InvokeAnnouce(uint no, OperationNoticeAnnouceData announceData)
    {
        StreamingLive.NoticeGroup.UpdateCurrentAnnounce(/* … */);
        StreamingLive.NoticeGroup.UpdateCurrentAnnounce(/* … */);
        StreamingLive.NoticeGroup.UpdateCurrentAnnounce(/* … */);
        StreamingLive.NoticeGroup.UpdateCurrentAnnounce(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    private void InvokeAnnouceFromServerData(NoticeGroup.MessageType messageType, NoticeGroupServerDataElement serverData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B25;
        StreamingLive.NoticeGroupServerDataElement.GetMessage(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x22 == 0) goto B26;
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B16;

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B14:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B16:

    B17:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B23;

    B19:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B23;

    B21:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B23:

    B24:
        StreamingLive.NoticeGroup.InvokeAnnouce(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void InvokeEmergency(uint no, NoticeGroup.EmergencyType type)
    {
        // cmp w8, w2
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    private void InvokePenlightTalk(OperationNoticePenlightTalkPayload data, List<PenlightTalkAggregationResult> histories)
    {
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x8 != 0) goto B9;

    B5:
        return;

    B6:
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        return;

    B8:
        if (x8 == 0) goto B5;

    B9:
        CallIndirect(x9);
        return;
    }

    private void InvokeServerDataEvent()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B102;
        if (x20 == 0) goto B122;
        if (x8 == 0) goto B123;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (x8 == 0) goto B9;
        CallIndirect(x9);

    B9:
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B41;
        CallIndirect(x9);
        goto B41;

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B16;
        if (x8 == 0) goto B16;
        CallIndirect(x9);

    B16:
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B41;
        CallIndirect(x9);
        goto B41;

    B19:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B23;
        CallIndirect(x9);

    B23:
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B41;
        CallIndirect(x9);
        goto B41;

    B26:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B30;
        if (x8 == 0) goto B30;
        CallIndirect(x9);

    B30:
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B41;
        CallIndirect(x9);
        goto B41;

    B33:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        StreamingLive.NoticeGroup.GetLastOpenState(/* … */);
        StreamingLive.NoticeGroup.InvokeStageState(/* … */);
        StreamingLive.NoticeGroup.InvokeEmergency(/* … */);
        goto B41;

    B35:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        StreamingLive.NoticeGroup.GetLastOpenState(/* … */);
        if (x8 == 0) goto B38;
        CallIndirect(x9);

    B38:
        if (x8 == 0) goto B134;
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        if (x8 == 0) goto B41;
        CallIndirect(x9);

    B41:
        if (x8 == 0) goto B124;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (w8 == 0) goto B50;
        if (x8 == 0) goto B50;
        CallIndirect(x9);
        goto B50;

    B46:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B50;
        if (x8 == 0) goto B50;
        CallIndirect(x9);

    B50:
        if (x8 == 0) goto B52;
        StreamingLive.NoticeGroup.InvokeAnnouceFromServerData(/* … */);
        StreamingLive.NoticeGroup.InvokeAnnouceFromServerData(/* … */);
        StreamingLive.NoticeGroup.InvokeAnnouceFromServerData(/* … */);
        StreamingLive.NoticeGroup.InvokeAnnouceFromServerData(/* … */);

    B52:
        if (x8 == 0) goto B102;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        goto B61;

    B55:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        goto B61;

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        goto B61;

    B59:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;

    B61:

    B62:
        if (x8 == 0) goto B128;
        if (x8 == 0) goto B102;
        if (x1 == 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B77;

    B67:
        if (x9 == 0) goto B113;
        // cmp w23, w10
        if (ArmCondition.GE) goto B78;
        if (x8 == 0) goto B116;
        UnresolvedCall();
        if (x8 == 0) goto B115;
        if (x8 == 0) goto B119;
        // cmp w23, w9
        if (ArmCondition.HS) goto B114;
        if (x8 == 0) goto B117;
        if (x25 == 0) goto B118;
        // cmp w9, w8
        if (ArmCondition.HS) goto B120;
        UnresolvedCall();
        if (x8 != 0) goto B67;

    B77:
        UnresolvedCall();
        goto B189;

    B78:
        if (x22 == 0) goto B100;
        if (x8 == 0) goto B100;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B132;
        if (x23 == 0) goto B133;
        // cmp w8, #1
        if (ArmCondition.LT) goto B101;
        goto B85;

    B84:
        // cmp w24, w8
        if (ArmCondition.GE) goto B101;

    B85:
        if (x27 == 0) goto B121;
        if (x8 == 0) goto B84;
        if (x1 == 0) goto B84;
        if (x8 == 0) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        if (x12 == 0) goto B126;
        if (x9 == 0) goto B97;
        // cmp w8, #1
        if (ArmCondition.LT) goto B98;

    B93:
        if (x13 == 0) goto B130;
        // cmp w10, w14
        if (ArmCondition.HS) goto B112;
        // cmp w8, w10
        if (ArmCondition.NE) goto B93;
        goto B98;

    B97:
        // cmp w8, #1
        if (ArmCondition.GE) goto B129;

    B98:
        if (x21 == 0) goto B125;
        UnresolvedCall();
        goto B84;

    B100:

    B101:
        // cmp w9, w10
        if (ArmCondition.NE) goto B103;

    B102:
        return;

    B103:
        // cmp w10, #3
        if (ArmCondition.EQ) goto B110;
        // cmp w10, #2
        if (ArmCondition.EQ) goto B108;
        // cmp w10, #1
        if (ArmCondition.NE) goto B102;
        if (x10 == 0) goto B102;
        CallIndirect(x8);
        goto B102;

    B108:
        if (x10 == 0) goto B102;
        CallIndirect(x8);
        goto B102;

    B110:
        if (x10 == 0) goto B102;
        CallIndirect(x8);
        goto B102;

    B112:
        UnresolvedCall();
        goto B189;

    B113:
        UnresolvedCall();
        goto B189;

    B114:
        UnresolvedCall();
        goto B189;

    B115:
        UnresolvedCall();
        goto B189;

    B116:
        UnresolvedCall();
        goto B189;

    B117:
        UnresolvedCall();
        goto B189;

    B118:
        UnresolvedCall();
        goto B189;

    B119:
        UnresolvedCall();
        goto B189;

    B120:
        UnresolvedCall();
        goto B189;

    B121:
        UnresolvedCall();
        goto B189;

    B122:
        UnresolvedCall();
        goto B189;

    B123:
        UnresolvedCall();
        goto B189;

    B124:
        UnresolvedCall();
        goto B189;

    B125:
        UnresolvedCall();
        goto B189;

    B126:
        UnresolvedCall();
        goto B189;

    B127:
        UnresolvedCall();
        goto B189;

    B128:
        UnresolvedCall();
        goto B189;

    B129:
        if (x8 != 0) goto B131;

    B130:
        UnresolvedCall();
        goto B189;

    B131:
        UnresolvedCall();
        goto B189;

    B132:
        UnresolvedCall();
        goto B189;

    B133:
        UnresolvedCall();
        goto B189;

    B134:
        UnresolvedCall();
        goto B189;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B183;

    B183:
        // cmp w1, #1
        if (ArmCondition.NE) goto B190;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B187;
        UnresolvedCall();

    B187:
        CP.LogUtility.LogException(/* … */);
        goto B102;

    B188:
        UnresolvedCall();
        UnresolvedCall();

    B189:
        UnresolvedCall();

    B190:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InvokeStageState(uint no, NoticeGroup.StageState state)
    {
        // cmp w8, w2
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
    }

    public void Join(string groupId)
    {
        CP.Realtime.Group.StaticJoinSerial(/* … */);
        return;
    }

    private void OnFinishNoticeGroupDataAPI(APICore<EmptyRequest, NoticeGroupServerData> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        CP.Realtime.Group.StaticJoinSerial(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishPollingVerifyAPI(APICore<EmptyRequest, NoticeGroupServerData> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.StreamingLive.NoticeGroup.InvokeServerDataEvent);

    B5:
        StreamingLive.NoticeGroup.ClearAnnounce(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnJoinGroup(string groupId)
    {
        CP.Realtime.Group.OnJoinGroup(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        StreamingLive.NoticeGroup.RequestSync(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    protected override void OnJoinGroupFailed(Group.JoinFailedCause cause)
    {
        return;
    }

    protected override void OnLeaveGroup(string groupId)
    {
        CP.Realtime.Group.OnLeaveGroup(/* … */);
        return;
    }

    protected void OnReceiveOperationNotice(string channelName, ref GroupMessagePacketData packetData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B6;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        if ((w22 & (1UL << 1)) == 0) goto B10;
        // cmp w8, w23
        if (ArmCondition.EQ) goto B10;
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        if ((w22 & (1UL << 2)) == 0) goto B12;
        StreamingLive.NoticeGroup.InvokeAnnouce(/* … */);

    B12:
        if ((w22 & (1UL << 3)) == 0) goto B16;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B16;
        if (x8 == 0) goto B16;
        CallIndirect(x9);

    B16:
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        return;

    B18:
        UnresolvedCall();
    }

    private void OnReceivePenlightTalkAggregationResult(string channelName, ref GroupMessagePacketData packetData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        return;
    }

    protected void OnReceivePenlightTalkNotice(string channelName, ref GroupMessagePacketData packetData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.GroupMessagePacketData.GetObject<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, w10
        if (ArmCondition.EQ) goto B7;
        // cmp w10, #3
        if (ArmCondition.EQ) goto B8;
        // cmp w10, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w10, #1
        if (ArmCondition.NE) goto B7;
        if (x10 != 0) goto B11;

    B7:
        return;

    B8:
        if (x10 == 0) goto B7;
        CallIndirect(x8);
        return;

    B10:
        if (x10 == 0) goto B7;

    B11:
        CallIndirect(x8);
        return;
    }

    protected override void OnResponse(uint ver, uint cmd, uint status, byte[] payload, bool reliable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Realtime.Group.OnResponse(/* … */);
        // cmp w23, #2
        if (ArmCondition.NE) goto B7;
        // cmp w22, w8
        if (ArmCondition.NE) goto B7;
        // cmp w21, #1
        if (ArmCondition.NE) goto B6;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.Realtime.Group.RegisterChannel(/* … */);
        CP.Realtime.Group.InvokeJoinGroup(/* … */);
        goto B7;

    B6:
        CP.Realtime.Group.InvokeJoinGroupFailed(/* … */);

    B7:
        return;
    }

    public void RequestAnnounceRefresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        StreamingLive.NoticeGroup.ClearAnnounce(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x3);
    }

    public void RequestSync(bool resetStatus = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B4;
        StreamingLive.NoticeGroup.ClearAnnounce(/* … */);

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailJumpIndirect(x3);
    }

    public override void Reset()
    {
        CP.Realtime.Group.Reset(/* … */);
        return;
    }

    public void SendAdmissionLimit(NoticeGroup.AdmissionType admissionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        _ = CP.Realtime.Group.PrimaryGroupId;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendAnnounceText(string message, int count, byte place, byte userType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.Realtime.Group.PrimaryGroupId;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendEmergency(NoticeGroup.EmergencyType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        _ = CP.Realtime.Group.PrimaryGroupId;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendPenlightTalkAggregationResult(in PenlightTalkAggregationResult result)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Group.PrimaryGroupId;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendPenlightTalkNotice(OperationNoticePenlightTalkPayload data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.Realtime.Group.PrimaryGroupId;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SendStageOpen(NoticeGroup.StageState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        _ = CP.Realtime.Group.PrimaryGroupId;
        CP.Realtime.Group.SendMessage<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void SetupLiveId(int virtualLiveId, int virtualLiveScheduleId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void StartSync()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    public void StopSync()
    {
        return;
    }

    public void Update()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s2
        if (ArmCondition.LE) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 == 0) goto B12;

    B3:
        _ = CP.Realtime.Group.IsJoined;
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B4:
        if (w9 == 0) goto B10;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B11;
        if (x8 == 0) goto B14;
        CP.Realtime.Group.StaticJoinSerial(/* … */);

    B10:

    B11:
        return;

    B12:
        StreamingLive.NoticeGroup.RequestSync(/* … */);
        _ = CP.Realtime.Group.IsJoined;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B11;

    B14:
        UnresolvedCall();
    }

    private void UpdateCurrentAnnounce(NoticeGroup.MessageType messageType, byte targetUserType, byte targetPlace, ref OperationNoticeAnnouceData announceData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // tst w8, w22
        if (ArmCondition.EQ) goto B10;
        // tst w8, w21
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B8;
        // cmp w25, w24
        if (ArmCondition.NE) goto B8;
        goto B10;

    B8:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public NoticeGroup.AdmissionType get_CurrentAdmissionType()
    {
        return Result();
    }

    public NoticeGroup.ConnectionStep get_CurrentConnectionStep()
    {
        return Result();
    }

    public NoticeGroup.EmergencyType get_CurrentEmergency()
    {
        return Result();
    }

    public OperationNoticePenlightTalkPayload.Status get_CurrentPenlightTalkState()
    {
        return Result();
    }

    public NoticeGroup.StageState get_CurrentStageState()
    {
        return Result();
    }

    public bool get_IsEntranceLimitOfTicket()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        goto B6;

    B3:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B4:
        if (w8 == 0) goto B10;
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if (w0 == 0) goto B8;

    B6:
        return Result();

    B10:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        if (w0 != 0) goto B6;

    B8:
        return Result();
    }

    public bool get_IsStageOpen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B5;

    B4:
        return Result();

    B5:
        // cmp w8, #1
        if (ArmCondition.HI) goto B9;
        if (w8 == 0) goto B4;
        // cmp w8, #0x63
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B4;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public Action get_OnJoined()
    {
        return Result();
    }

    public Action<uint, NoticeGroup.AdmissionType> get_OnReceiveAdmissionLimit()
    {
        return Result();
    }

    public Action<uint, OperationNoticeAnnouceData> get_OnReceiveAnnouceText()
    {
        return Result();
    }

    public Action<uint, NoticeGroup.EmergencyType> get_OnReceiveEmergency()
    {
        return Result();
    }

    public Action<PenlightTalkAggregationResult> get_OnReceivePenlightTalkAggregation()
    {
        return Result();
    }

    public Action<OperationNoticePenlightTalkPayload> get_OnReceivePenlightTalkEnd()
    {
        return Result();
    }

    public Action<OperationNoticePenlightTalkPayload, List<PenlightTalkAggregationResult>> get_OnReceivePenlightTalkResult()
    {
        return Result();
    }

    public Action<OperationNoticePenlightTalkPayload, List<PenlightTalkAggregationResult>> get_OnReceivePenlightTalkStart()
    {
        return Result();
    }

    public Action<uint, NoticeGroup.StageState> get_OnReceiveStageState()
    {
        return Result();
    }

    public uint get_OperationNoticeNo()
    {
        return Result();
    }

    public bool get_PauseSync()
    {
        return Result();
    }

    public NoticeGroupServerData get_ServerData()
    {
        return Result();
    }

    private void set_CurrentAdmissionType(NoticeGroup.AdmissionType value)
    {
        return;
    }

    private void set_CurrentConnectionStep(NoticeGroup.ConnectionStep value)
    {
        return;
    }

    private void set_CurrentEmergency(NoticeGroup.EmergencyType value)
    {
        return;
    }

    private void set_CurrentPenlightTalkState(OperationNoticePenlightTalkPayload.Status value)
    {
        return;
    }

    private void set_CurrentStageState(NoticeGroup.StageState value)
    {
        return;
    }

    public void set_OnJoined(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveAdmissionLimit(Action<uint, NoticeGroup.AdmissionType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveAnnouceText(Action<uint, OperationNoticeAnnouceData> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveEmergency(Action<uint, NoticeGroup.EmergencyType> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePenlightTalkAggregation(Action<PenlightTalkAggregationResult> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePenlightTalkEnd(Action<OperationNoticePenlightTalkPayload> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePenlightTalkResult(Action<OperationNoticePenlightTalkPayload, List<PenlightTalkAggregationResult>> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceivePenlightTalkStart(Action<OperationNoticePenlightTalkPayload, List<PenlightTalkAggregationResult>> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnReceiveStageState(Action<uint, NoticeGroup.StageState> value)
    {
        TailCall(Unresolved);
    }

    public void set_OperationNoticeNo(uint value)
    {
        return;
    }

    private void set_PauseSync(bool value)
    {
        return;
    }

    private void set_ServerData(NoticeGroupServerData value)
    {
        TailCall(Unresolved);
    }

}
