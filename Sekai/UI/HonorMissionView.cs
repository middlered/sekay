// Sekai.UI.HonorMissionView
namespace Sekai.UI;

class HonorMissionView
{
    public HonorMissionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateMissionList()
    {
        // Generated implementations: 4, 200 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B150;
        MasterDataManager.GetMasterHonorMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B155;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B247:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<HonorMissionCell.ViewData>(/* … */);
        if (x21 == 0) goto B141;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B142;
        if (x0 == 0) goto B143;
        UserDataManager.GetHonorMission(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B144;
        if (x0 == 0) goto B140;
        UserDataManager.GetMissionStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B145;
        UnresolvedCall();
        goto B7;

    B20:

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B156;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B25;
        if (x23 != 0) goto B248;
        goto B26;

    B25:
        UnresolvedCall();
        if (x23 != 0) goto B248;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B248:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B151;
        if (x9 == 0) goto B249;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B249:
        UnresolvedCall();
        goto B250;

    B35:

    B250:
        CallIndirect(x9);
        if (x0 == 0) goto B128;
        goto B39;

    B38:
        if (x22 == 0) goto B128;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B251;
        UnresolvedCall();
        CallConstructor<UI.HonorMissionView.<>c__DisplayClass9_0>(/* … */);
        if (x23 == 0) goto B130;
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);
        if (x22 == 0) goto B129;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B61;
        if (x8 == 0) goto B135;
        if (x8 == 0) goto B134;
        if (x9 == 0) goto B136;
        // cmp w8, w9
        if (ArmCondition.GT) goto B38;
        if (x21 == 0) goto B147;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B38;

    B61:
        if (x21 == 0) goto B146;
        UnresolvedCall();
        goto B38;

    B251:
        if (x23 == 0) goto B71;

    B64:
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

    B71:
        if (x22 != 0) goto B152;
        // cmp w19, #9
        if (ArmCondition.EQ) goto B252;
        if (w19 != 0) goto B127;

    B252:
        if (w8 == 0) goto B77;
        if (x23 != 0) goto B253;
        goto B78;

    B77:
        UnresolvedCall();
        if (x23 != 0) goto B253;

    B78:
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B253:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B153;
        if (x9 == 0) goto B254;

    B84:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B87;
        if (ArmCondition.NE) goto B84;

    B254:
        UnresolvedCall();
        goto B255;

    B87:

    B255:
        CallIndirect(x9);
        if (x0 == 0) goto B131;
        goto B91;

    B90:
        if (x22 == 0) goto B131;

    B91:
        if (x9 == 0) goto B95;

    B93:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B93;

    B95:
        UnresolvedCall();
        goto B97;

    B96:

    B97:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B115;
        UnresolvedCall();
        CallConstructor<UI.HonorMissionView.<>c__DisplayClass9_1>(/* … */);
        if (x23 == 0) goto B133;
        if (x9 == 0) goto B103;

    B101:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B104;
        if (ArmCondition.NE) goto B101;

    B103:
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        CallIndirect(x8);
        if (x22 == 0) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B113;
        if (x8 == 0) goto B138;
        if (x8 == 0) goto B137;
        if (x9 == 0) goto B139;
        // cmp w8, w9
        if (ArmCondition.GT) goto B90;
        if (x21 == 0) goto B149;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B90;

    B113:
        if (x21 == 0) goto B148;
        UnresolvedCall();
        goto B90;

    B115:
        if (x23 == 0) goto B123;

    B116:
        if (x9 == 0) goto B120;

    B118:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B121;
        if (ArmCondition.NE) goto B118;

    B120:
        UnresolvedCall();
        goto B122;

    B121:

    B122:
        CallIndirect(x8);

    B123:
        if (x22 != 0) goto B154;
        // cmp w19, #0xe
        if (ArmCondition.EQ) goto B126;
        if (w19 != 0) goto B127;

    B126:
        UnresolvedCall();
        UI.HonorMissionView.SortHonorMission(/* … */);

    B127:
        return;

    B128:
        UnresolvedCall();
        goto B245;

    B129:
        UnresolvedCall();
        goto B245;

    B130:
        UnresolvedCall();
        goto B245;

    B131:
        UnresolvedCall();
        goto B245;

    B132:
        UnresolvedCall();
        goto B245;

    B133:
        UnresolvedCall();
        goto B245;

    B134:
        UnresolvedCall();
        goto B245;

    B135:
        UnresolvedCall();
        goto B245;

    B136:
        UnresolvedCall();
        goto B245;

    B137:
        UnresolvedCall();
        goto B245;

    B138:
        UnresolvedCall();
        goto B245;

    B139:
        UnresolvedCall();
        goto B245;

    B140:
        UnresolvedCall();
        goto B245;

    B141:
        UnresolvedCall();
        goto B245;

    B142:
        UnresolvedCall();
        goto B245;

    B143:
        UnresolvedCall();
        goto B245;

    B144:
        UnresolvedCall();
        goto B245;

    B145:
        UnresolvedCall();
        goto B245;

    B146:
        UnresolvedCall();
        goto B245;

    B147:
        UnresolvedCall();
        goto B245;

    B148:
        UnresolvedCall();
        goto B245;

    B149:
        UnresolvedCall();
        goto B245;

    B150:
        UnresolvedCall();
        goto B245;

    B151:
        UnresolvedCall();
        goto B245;

    B152:
        UnresolvedCall();
        goto B245;

    B153:
        UnresolvedCall();
        goto B245;

    B154:
        UnresolvedCall();
        goto B245;

    B155:
        UnresolvedCall();
        goto B245;

    B156:
        UnresolvedCall();
        goto B245;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;
        goto B178;

    B178:
        goto B239;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B215;
        goto B227;
        goto B227;
        goto B227;
        goto B256;
        goto B256;
        goto B256;
        goto B227;
        goto B227;
        goto B227;
        goto B227;
        goto B215;
        goto B215;

    B215:
        // cmp w22, #1
        if (ArmCondition.NE) goto B218;
        UnresolvedCall();
        UnresolvedCall();
        goto B21;

    B218:
        UnresolvedCall();
        goto B239;
        goto B256;
        goto B256;
        goto B256;
        goto B256;
        goto B227;
        goto B227;
        goto B227;
        goto B256;

    B227:
        // cmp w22, #1
        if (ArmCondition.NE) goto B231;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B116;
        goto B123;

    B231:
        UnresolvedCall();
        goto B239;
        goto B256;
        goto B256;

    B256:
        // cmp w22, #1
        if (ArmCondition.NE) goto B238;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B64;
        goto B71;

    B238:
        UnresolvedCall();

    B239:
        // cmp w22, #1
        if (ArmCondition.NE) goto B246;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B244;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B243;
        UnresolvedCall();

    B243:
        CP.LogUtility.LogException(/* … */);
        goto B127;

    B244:
        UnresolvedCall();
        UnresolvedCall();

    B245:
        UnresolvedCall();

    B246:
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
        if (x23 == 0) goto B60;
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
        if (x0 == 0) goto B60;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B59:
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

    B60:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(Action<HonorMissionCell.ViewData, bool> onClickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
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

    private void SortHonorMission()
    {
        // Generated implementations: 2, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<UI.HonorMissionView.<>c__DisplayClass10_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterHonorMissionTypeOrders(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B12:
        return;

    B13:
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
        HonorMissionCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

}
