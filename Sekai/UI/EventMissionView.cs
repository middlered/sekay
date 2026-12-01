// Sekai.UI.EventMissionView
namespace Sekai.UI;

class EventMissionView
{
    public EventMissionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private EventMissionCell CastCell<T>(T item)
    {
        if (x24 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B4;

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B3:
        UnresolvedCall();
        goto B6;

    B4:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B3;

    B5:

    B6:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B20;

    B9:
        if ((w10 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        // cmp w8, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B14:
        if (w8 == 0) goto B24;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B26:
        UnresolvedCall();
    }

    public void CreateMissionList()
    {
        // Generated implementations: 4, 268 bytes total.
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

    B2:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B140;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B149;
        MasterDataManager.GetMasterEventMissionsByEventId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<EventMissionCellViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B150;
        UserDataManager.HasPurchasedAnyColorfulPass(/* … */);
        if (x24 == 0) goto B151;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x25 == 0) goto B154;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B165;

    B17:
        if (w8 == 0) goto B155;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B166;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B156;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B167;

    B23:
        // cmp w8, #2
        if (ArmCondition.LS) goto B157;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B168;

    B26:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B158;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B159;
        CallIndirect(x9);
        if (w8 == 0) goto B34;
        if (x22 != 0) goto B38;
        goto B35;

    B31:
        if (x0 == 0) goto B152;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B153;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B140;

    B34:
        UnresolvedCall();
        if (x22 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;
        goto B41;

    B40:
        // cmp w8, #2
        // cmp x19, x8
        if (ArmCondition.GE) goto B48;

    B41:
        MissionUtility.GetEventMissionViewData(/* … */);
        if (x1 == 0) goto B145;
        if (x8 == 0) goto B146;
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;
        if (x0 == 0) goto B148;
        UnresolvedCall();
        // cmp x19, x8
        if (ArmCondition.LT) goto B41;
        goto B48;

    B47:

    B48:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B51;
        if (x26 != 0) goto B281;
        goto B52;

    B51:
        UnresolvedCall();
        if (x26 != 0) goto B281;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B281:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B160;
        if (x9 == 0) goto B282;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B282:
        UnresolvedCall();
        goto B283;

    B61:

    B283:
        CallIndirect(x9);

    B63:
        if (x25 == 0) goto B141;
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B80;
        if (x25 == 0) goto B142;
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B77:

    B78:
        CallIndirect(x8);
        if (x24 == 0) goto B143;
        UnresolvedCall();
        goto B63;

    B80:
        if (x26 == 0) goto B88;

    B81:
        if (x9 == 0) goto B85;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B83;

    B85:
        UnresolvedCall();
        goto B87;

    B86:

    B87:
        CallIndirect(x8);

    B88:
        if (x25 != 0) goto B161;
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B91;
        if (w19 != 0) goto B140;

    B91:
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B93:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        if ((w9 & (1UL << 0)) != 0) goto B284;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B98;
        goto B99;

    B284:
        if ((w9 & (1UL << 0)) != 0) goto B99;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B144;
        if (x0 == 0) goto B106;
        _ = UserMissionStatus.MissionStatus;
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if (x0 == 0) goto B147;
        _ = UserMissionStatus.MissionStatus;
        UnresolvedCall();
        System.Enum.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B93;
        if (x0 == 0) goto B169;
        UnresolvedCall();
        goto B93;

    B106:
        if (x0 == 0) goto B164;
        UnresolvedCall();
        goto B93;

    B108:
        goto B93;

    B109:

    B110:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 != 0) goto B163;
        // cmp w19, #0x14
        if (ArmCondition.EQ) goto B113;
        if (w19 != 0) goto B140;

    B113:
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        if (x25 != 0) goto B119;
        if (w9 != 0) goto B118;
        UnresolvedCall();

    B118:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B119:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        if (x25 != 0) goto B125;
        if (w9 != 0) goto B124;
        UnresolvedCall();

    B124:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B125:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B170;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B129;
        if (x0 == 0) goto B133;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1
        if (ArmCondition.NE) goto B133;

    B129:
        if (x0 == 0) goto B171;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B172;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B173;
        EventMissionCell.Setup(/* … */);
        goto B139;

    B133:
        if (x0 == 0) goto B174;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B175;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B176;
        EventMissionCell.Setup(/* … */);
        if (x0 == 0) goto B177;
        EventMissionCell.SetAllProgress(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B178;
        UnresolvedCall();

    B139:
        UI.EventMissionView.SetNothing(/* … */);

    B140:
        return;

    B141:
        UnresolvedCall();
        goto B279;

    B142:
        UnresolvedCall();
        goto B279;

    B143:
        UnresolvedCall();
        goto B279;

    B144:
        UnresolvedCall();
        goto B279;

    B145:
        UnresolvedCall();
        goto B279;

    B146:
        UnresolvedCall();
        goto B279;

    B147:
        UnresolvedCall();
        goto B279;

    B148:
        UnresolvedCall();
        goto B279;

    B149:
        UnresolvedCall();
        goto B279;

    B150:
        UnresolvedCall();
        goto B279;

    B151:
        UnresolvedCall();
        goto B279;

    B152:
        UnresolvedCall();
        goto B279;

    B153:
        UnresolvedCall();
        goto B279;

    B154:
        UnresolvedCall();
        goto B279;

    B155:
        UnresolvedCall();
        goto B279;

    B156:
        UnresolvedCall();
        goto B279;

    B157:
        UnresolvedCall();
        goto B279;

    B158:
        UnresolvedCall();
        goto B279;

    B159:
        UnresolvedCall();
        goto B279;

    B160:
        UnresolvedCall();
        goto B279;

    B161:
        UnresolvedCall();
        goto B279;

    B162:
        UnresolvedCall();
        goto B279;

    B163:
        UnresolvedCall();
        goto B279;

    B164:
        UnresolvedCall();
        goto B279;

    B165:
        UnresolvedCall();
        UnresolvedCall();
        goto B279;

    B166:
        UnresolvedCall();
        UnresolvedCall();
        goto B279;

    B167:
        UnresolvedCall();
        UnresolvedCall();
        goto B279;

    B168:
        UnresolvedCall();
        UnresolvedCall();
        goto B279;

    B169:
        UnresolvedCall();
        goto B279;

    B170:
        UnresolvedCall();
        goto B279;

    B171:
        UnresolvedCall();
        goto B279;

    B172:
        UnresolvedCall();
        goto B279;

    B173:
        UnresolvedCall();
        goto B279;

    B174:
        UnresolvedCall();
        goto B279;

    B175:
        UnresolvedCall();
        goto B279;

    B176:
        UnresolvedCall();
        goto B279;

    B177:
        UnresolvedCall();
        goto B279;

    B178:
        UnresolvedCall();
        goto B279;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B253;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B253;
        goto B253;

    B253:
        goto B273;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B263;
        goto B268;
        goto B268;
        goto B268;
        goto B268;

    B263:
        // cmp w25, #1
        if (ArmCondition.NE) goto B266;
        UnresolvedCall();
        UnresolvedCall();
        goto B110;

    B266:
        UnresolvedCall();
        goto B273;
        goto B268;

    B268:
        // cmp w25, #1
        if (ArmCondition.NE) goto B272;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B81;
        goto B88;

    B272:
        UnresolvedCall();

    B273:
        // cmp w25, #1
        if (ArmCondition.NE) goto B280;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B278;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B277;
        UnresolvedCall();

    B277:
        CP.LogUtility.LogException(/* … */);
        goto B139;

    B278:
        UnresolvedCall();
        UnresolvedCall();

    B279:
        UnresolvedCall();

    B280:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<int> GetReceivableMissionAll(ref List<MasterResourceBox> receiveItemList)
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

    B2:
        if (x22 == 0) goto B57;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B56;
        if (x0 == 0) goto B9;
        _ = UserMissionStatus.IsAchieved;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B59;
        _ = MasterEventMissionModel.Rewards;
        if (x0 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B55;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B54;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B22;

    B26:
        if (x0 == 0) goto B60;
        _ = MasterEventMissionModel.Id;
        if (x21 == 0) goto B61;
        UnresolvedCall();
        goto B9;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x21 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.GE) goto B52;
        if (x0 == 0) goto B57;
        _ = EventMissionCell.IsExistData;
        if (w0 == 0) goto B52;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        _ = UserMissionStatus.IsAchieved;
        if (w0 == 0) goto B52;
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        _ = MasterEventMissionModel.Rewards;
        if (x0 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B57;
        if (x0 == 0) goto B57;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B57;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B44;

    B48:
        if (x8 == 0) goto B57;
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        _ = MasterEventMissionModel.Id;
        UnresolvedCall();

    B52:
        return Result();

    B53:
        UnresolvedCall();
        goto B62;

    B54:
        UnresolvedCall();
        goto B62;

    B55:
        UnresolvedCall();
        goto B62;

    B56:
        UnresolvedCall();
        goto B62;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B71;
        goto B71;
        goto B71;
        goto B74;
        goto B71;

    B71:
        goto B77;
        goto B74;
        goto B74;

    B74:
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B30;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(Action<EventMissionCellViewData, bool> onClickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnClickCell(MissionCellBase cellBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UI.EventMissionView.CastCell<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B10;
        _ = UserMissionStatus.IsAchieved;

    B10:
        if (x8 == 0) goto B4;
        CallIndirect(x9);
        return;

    B12:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UI.EventMissionView.CastCell<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UI.EventMissionView.CastCell<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B9;
        EventMissionCell.Setup(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B8:
        UnresolvedCall();
    }

    public void SetActive(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetNothing()
    {
        // Generated implementations: 1, 92 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        EventUtility.GetMasterEventInSession(/* … */);
        if (x0 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterEventMissionsByEventId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B11:
        goto B28;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x21 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        UserDataManager.GetMissionStatus(/* … */);
        if (x0 == 0) goto B28;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #1

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public EventMissionCell get_AllClearCell()
    {
        return Result();
    }

    public bool get_HasMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        _ = EventMissionCell.IsExistData;
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B9;
        _ = UserMissionStatus.IsReceived;

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool get_IsWithinCurrentTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UI.EventMissionView.HasMission;
        if (w0 == 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w21 & (1UL << 0)) == 0) goto B7;
        if (x8 == 0) goto B16;
        if (x8 != 0) goto B9;
        goto B16;

    B7:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;

    B9:
        if (x0 == 0) goto B16;
        _ = MasterEventMissionModel.EventId;
        if (x19 == 0) goto B16;
        MasterDataManager.GetMasterEvent(/* … */);
        if (x0 == 0) goto B16;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        TimeUtility.IsWithinCurrentTime(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

}
