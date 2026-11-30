// Sekai.UI.NormalMissionView
namespace Sekai.UI;

class NormalMissionView
{
    public NormalMissionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateMissionList()
    {
        // Generated implementations: 6, 276 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B162;
        MasterDataManager.GetMasterNormalMissions(/* … */);
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B22;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B167;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<NormalMissionCell.ViewData>(/* … */);
        if (x21 == 0) goto B155;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B156;
        if (x0 == 0) goto B152;
        UserDataManager.GetNormalMission(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B153;
        if (x0 == 0) goto B154;
        UserDataManager.GetMissionStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B157;
        UnresolvedCall();
        goto B7;

    B20:

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B168;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B25;
        if (x22 != 0) goto B29;
        goto B26;

    B25:
        UnresolvedCall();
        if (x22 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B32;
        if (x22 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x22 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B163;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B140;
        goto B46;

    B45:
        if (x21 == 0) goto B140;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B142;
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);
        if (x21 == 0) goto B141;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B68;
        if (x8 == 0) goto B147;
        if (x8 == 0) goto B146;
        if (x9 == 0) goto B148;
        // cmp w8, w9
        if (ArmCondition.GT) goto B45;
        if (x20 == 0) goto B159;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B45;

    B68:
        if (x20 == 0) goto B158;
        UnresolvedCall();
        goto B45;

    B70:
        if (x22 == 0) goto B78;

    B71:
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B77;

    B76:

    B77:
        CallIndirect(x8);

    B78:
        if (x21 != 0) goto B164;
        // cmp w19, #0xa
        if (ArmCondition.EQ) goto B81;
        if (w19 != 0) goto B139;

    B81:
        if (w8 == 0) goto B84;
        if (x22 != 0) goto B88;
        goto B85;

    B84:
        UnresolvedCall();
        if (x22 != 0) goto B88;

    B85:
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B88:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B91;
        if (x22 != 0) goto B95;
        goto B92;

    B91:
        UnresolvedCall();
        if (x22 != 0) goto B95;

    B92:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B95:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B165;
        if (x9 == 0) goto B100;

    B98:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B98;

    B100:
        UnresolvedCall();
        goto B102;

    B101:

    B102:
        CallIndirect(x8);
        if (x0 == 0) goto B143;
        goto B105;

    B104:
        if (x21 == 0) goto B143;

    B105:
        if (x9 == 0) goto B109;

    B107:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B107;

    B109:
        UnresolvedCall();
        goto B111;

    B110:

    B111:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B129;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B145;
        if (x9 == 0) goto B117;

    B115:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B118;
        if (ArmCondition.NE) goto B115;

    B117:
        UnresolvedCall();
        goto B119;

    B118:

    B119:
        CallIndirect(x8);
        if (x21 == 0) goto B144;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B127;
        if (x8 == 0) goto B149;
        if (x8 == 0) goto B150;
        if (x9 == 0) goto B151;
        // cmp w8, w9
        if (ArmCondition.GT) goto B104;
        if (x20 == 0) goto B161;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B104;

    B127:
        if (x20 == 0) goto B160;
        UnresolvedCall();
        goto B104;

    B129:
        if (x22 == 0) goto B137;

    B130:
        if (x9 == 0) goto B134;

    B132:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B135;
        if (ArmCondition.NE) goto B132;

    B134:
        UnresolvedCall();
        goto B136;

    B135:

    B136:
        CallIndirect(x8);

    B137:
        if (x21 != 0) goto B166;
        UnresolvedCall();

    B139:
        return;

    B140:
        UnresolvedCall();
        goto B262;

    B141:
        UnresolvedCall();
        goto B262;

    B142:
        UnresolvedCall();
        goto B262;

    B143:
        UnresolvedCall();
        goto B262;

    B144:
        UnresolvedCall();
        goto B262;

    B145:
        UnresolvedCall();
        goto B262;

    B146:
        UnresolvedCall();
        goto B262;

    B147:
        UnresolvedCall();
        goto B262;

    B148:
        UnresolvedCall();
        goto B262;

    B149:
        UnresolvedCall();
        goto B262;

    B150:
        UnresolvedCall();
        goto B262;

    B151:
        UnresolvedCall();
        goto B262;

    B152:
        UnresolvedCall();
        goto B262;

    B153:
        UnresolvedCall();
        goto B262;

    B154:
        UnresolvedCall();
        goto B262;

    B155:
        UnresolvedCall();
        goto B262;

    B156:
        UnresolvedCall();
        goto B262;

    B157:
        UnresolvedCall();
        goto B262;

    B158:
        UnresolvedCall();
        goto B262;

    B159:
        UnresolvedCall();
        goto B262;

    B160:
        UnresolvedCall();
        goto B262;

    B161:
        UnresolvedCall();
        goto B262;

    B162:
        UnresolvedCall();
        goto B262;

    B163:
        UnresolvedCall();
        goto B262;

    B164:
        UnresolvedCall();
        goto B262;

    B165:
        UnresolvedCall();
        goto B262;

    B166:
        UnresolvedCall();
        goto B262;

    B167:
        UnresolvedCall();
        goto B262;

    B168:
        UnresolvedCall();
        goto B262;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;

    B196:
        goto B256;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B232;
        goto B244;
        goto B244;
        goto B244;
        goto B251;
        goto B251;
        goto B251;
        goto B244;
        goto B244;
        goto B244;
        goto B244;
        goto B232;
        goto B232;

    B232:
        // cmp w21, #1
        if (ArmCondition.NE) goto B235;
        UnresolvedCall();
        UnresolvedCall();
        goto B21;

    B235:
        UnresolvedCall();
        goto B256;
        goto B251;
        goto B251;
        goto B251;
        goto B251;
        goto B244;
        goto B244;
        goto B244;
        goto B251;

    B244:
        // cmp w21, #1
        if (ArmCondition.NE) goto B248;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B130;
        goto B137;

    B248:
        UnresolvedCall();
        goto B256;
        goto B251;
        goto B251;

    B251:
        // cmp w21, #1
        if (ArmCondition.NE) goto B255;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B71;
        goto B78;

    B255:
        UnresolvedCall();

    B256:
        // cmp w21, #1
        if (ArmCondition.NE) goto B263;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B261;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B260;
        UnresolvedCall();

    B260:
        CP.LogUtility.LogException(/* … */);
        goto B139;

    B261:
        UnresolvedCall();
        UnresolvedCall();

    B262:
        UnresolvedCall();

    B263:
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

    B2:
        if (x23 == 0) goto B40;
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
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B34;
        if (x0 == 0) goto B9;
        _ = UserMissionStatus.MissionStatus;
        if (w0 != 0) goto B9;
        if (x8 == 0) goto B35;
        if (x22 == 0) goto B36;
        // cmp w9, #1
        if (ArmCondition.LT) goto B27;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B32;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B22;
        if (x8 == 0) goto B38;

    B27:
        if (x24 == 0) goto B37;
        UnresolvedCall();
        goto B9;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return Result();

    B31:
        UnresolvedCall();
        goto B39;

    B32:
        UnresolvedCall();
        goto B39;

    B33:
        UnresolvedCall();
        goto B39;

    B34:
        UnresolvedCall();
        goto B39;

    B35:
        UnresolvedCall();
        goto B39;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B51;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B51;
        goto B51;

    B51:
        goto B55;
        goto B54;
        goto B54;

    B54:

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(Action<NormalMissionCell.ViewData, bool> onClickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener);

    B7:
        UnresolvedCall();
    }

    private void OnClickNormalMissionCell(MissionCellBase cellBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B10;
        _ = UserMissionStatus.MissionStatus;
        // cmp w0, #0
        if (x9 == 0) goto B9;

    B8:
        CallIndirect(x8);

    B9:
        return;

    B10:
        if (x9 != 0) goto B8;
        goto B9;

    B12:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B5:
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

    public bool get_HasMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void onCreateCell(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B6;
        NormalMissionCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

}
