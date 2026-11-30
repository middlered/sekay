// Sekai.UI.BeginnerMissionV2View
namespace Sekai.UI;

class BeginnerMissionV2View
{
    public BeginnerMissionV2View()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateMissionList()
    {
        // Generated implementations: 3, 124 bytes total.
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
        if (x0 == 0) goto B114;
        MasterDataManager.GetMasterBeginnerMissionV2s(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B21;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B124;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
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
        if (x23 == 0) goto B113;
        _ = MasterBeginnerMissionV2.BeginnerMissionV2Type;
        // cmp w0, #0x11
        if (ArmCondition.NE) goto B16;
        MissionUtility.GetBeginnerMissionV2ViewData(/* … */);
        UnresolvedCall();
        goto B7;

    B16:
        MissionUtility.GetBeginnerMissionV2ViewData(/* … */);
        if (x0 == 0) goto B126;
        UnresolvedCall();
        goto B7;

    B18:

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B22;
        UnresolvedCall();
        goto B201;

    B21:

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B25;
        if (x25 != 0) goto B29;
        goto B26;

    B25:
        UnresolvedCall();
        if (x25 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B115;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);

    B37:
        if (x24 == 0) goto B108;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x24 == 0) goto B109;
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
        if (x23 == 0) goto B110;
        UnresolvedCall();
        goto B37;

    B54:
        if (x25 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x24 != 0) goto B116;
        // cmp w26, #9
        if (ArmCondition.EQ) goto B65;
        if (w26 != 0) goto B107;

    B65:
        if (x0 == 0) goto B117;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B67:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B111;
        if (w8 == 0) goto B67;
        if (x0 == 0) goto B81;
        _ = UserMissionStatus.IsReceived;
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if (x0 == 0) goto B112;
        _ = UserMissionStatus.IsAchieved;
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (x22 == 0) goto B125;
        UnresolvedCall();
        goto B67;

    B81:
        if (x22 == 0) goto B123;
        UnresolvedCall();
        goto B67;

    B83:
        goto B67;

    B84:

    B85:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B118;
        // cmp w19, #0xe
        if (ArmCondition.EQ) goto B88;
        if (w19 != 0) goto B107;

    B88:
        if (w8 == 0) goto B91;
        if (x24 != 0) goto B95;
        goto B92;

    B91:
        UnresolvedCall();
        if (x24 != 0) goto B95;

    B92:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B95:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B98;
        if (x24 != 0) goto B102;
        goto B99;

    B98:
        UnresolvedCall();
        if (x24 != 0) goto B102;

    B99:
        if (w9 != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B102:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B119;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B120;
        BeginnerMissionCell.ViewData.SetProgress(/* … */);
        if (x0 == 0) goto B121;
        BeginnerMissionCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B122;
        UnresolvedCall();
        UnresolvedCall();

    B107:
        return;

    B108:
        UnresolvedCall();
        goto B201;

    B109:
        UnresolvedCall();
        goto B201;

    B110:
        UnresolvedCall();
        goto B201;

    B111:
        UnresolvedCall();
        goto B201;

    B112:
        UnresolvedCall();
        goto B201;

    B113:
        UnresolvedCall();
        goto B201;

    B114:
        UnresolvedCall();
        goto B201;

    B115:
        UnresolvedCall();
        goto B201;

    B116:
        UnresolvedCall();
        goto B201;

    B117:
        UnresolvedCall();
        goto B201;

    B118:
        UnresolvedCall();
        goto B201;

    B119:
        UnresolvedCall();
        goto B201;

    B120:
        UnresolvedCall();
        goto B201;

    B121:
        UnresolvedCall();
        goto B201;

    B122:
        UnresolvedCall();
        goto B201;

    B123:
        UnresolvedCall();
        goto B201;

    B124:
        UnresolvedCall();
        goto B201;

    B125:
        UnresolvedCall();
        goto B201;

    B126:
        UnresolvedCall();
        goto B201;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B177;
        goto B177;
        goto B177;
        goto B185;
        goto B185;
        goto B167;
        goto B185;
        goto B185;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;
        goto B167;

    B167:
        goto B195;
        goto B177;
        goto B177;
        goto B185;
        goto B185;
        goto B177;
        goto B185;
        goto B185;
        goto B185;
        goto B177;

    B177:
        // cmp w24, #1
        if (ArmCondition.NE) goto B180;
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B180:
        UnresolvedCall();
        goto B195;
        goto B190;
        goto B190;
        goto B190;
        goto B190;

    B185:
        // cmp w24, #1
        if (ArmCondition.NE) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        goto B85;

    B188:
        UnresolvedCall();
        goto B195;
        goto B190;

    B190:
        // cmp w24, #1
        if (ArmCondition.NE) goto B194;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B55;
        goto B62;

    B194:
        UnresolvedCall();

    B195:
        // cmp w24, #1
        if (ArmCondition.NE) goto B202;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B200;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B199;
        UnresolvedCall();

    B199:
        CP.LogUtility.LogException(/* … */);
        goto B107;

    B200:
        UnresolvedCall();
        UnresolvedCall();

    B201:
        UnresolvedCall();

    B202:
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
        if (x22 == 0) goto B48;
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
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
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
        if (x22 == 0) goto B47;
        if (x0 == 0) goto B9;
        _ = UserMissionStatus.IsAchieved;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x19 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B45;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B21;

    B25:
        if (x21 == 0) goto B50;
        UnresolvedCall();
        goto B9;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x21 == 0) goto B48;
        if (w8 == 0) goto B31;

    B30:
        return Result();

    B31:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B48;
        _ = UserMissionStatus.IsAchieved;
        if (w0 == 0) goto B30;
        if (x8 == 0) goto B48;
        if (x19 == 0) goto B48;
        // cmp w9, #1
        if (ArmCondition.LT) goto B43;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B48;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B38;
        if (x8 == 0) goto B48;

    B43:
        UnresolvedCall();
        goto B30;

    B44:
        UnresolvedCall();
        goto B51;

    B45:
        UnresolvedCall();
        goto B51;

    B46:
        UnresolvedCall();
        goto B51;

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:
        goto B57;
        goto B60;
        goto B60;
        goto B57;
        goto B60;
        goto B57;

    B57:
        goto B63;
        goto B60;
        goto B60;

    B60:
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(Action<BeginnerMissionCell.ViewData, bool> onClickCell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B8;
        _ = UserMissionStatus.IsAchieved;

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        BeginnerMissionCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.CreateViewItem);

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

    public BeginnerMissionCell.ViewData SetContentFirstIndex(int id)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x21 == 0) goto B10;
        UI.ListView.SetContentPosition(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 == 0) goto B10;
        UI.ListView.SetLoopListView(/* … */);
        UI.ListView.StartSnap(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B10:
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

}
