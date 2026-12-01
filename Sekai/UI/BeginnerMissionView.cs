// Sekai.UI.BeginnerMissionView
namespace Sekai.UI;

class BeginnerMissionView
{
    public BeginnerMissionView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CreateMissionList()
    {
        // Generated implementations: 3, 132 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        MasterDataManager.GetMasterBeginnerMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B121;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B202;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B203;

    B202:
        if ((w9 & (1UL << 0)) != 0) goto B203;

    B12:
        UnresolvedCall();

    B203:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B111;
        _ = MasterBeginnerMission.BeginnerMissionCategory;
        if (w0 != 0) goto B17;
        MissionUtility.GetBeginnerMissionViewData(/* … */);
        if (x0 == 0) goto B113;
        UnresolvedCall();

    B17:
        _ = MasterBeginnerMission.BeginnerMissionCategory;
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        MissionUtility.GetBeginnerMissionViewData(/* … */);
        UnresolvedCall();
        goto B7;

    B19:

    B204:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        goto B199;

    B22:

    B23:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B26;
        if (x25 != 0) goto B206;
        goto B27;

    B26:
        UnresolvedCall();
        if (x25 != 0) goto B206;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B206:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B115;
        if (x9 == 0) goto B207;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B207:
        UnresolvedCall();
        goto B208;

    B36:

    B208:
        CallIndirect(x9);

    B38:
        if (x24 == 0) goto B107;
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
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x24 == 0) goto B108;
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
        if (x23 == 0) goto B109;
        UnresolvedCall();
        goto B38;

    B55:
        if (x25 == 0) goto B63;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);

    B63:
        if (x24 != 0) goto B116;
        // cmp w26, #9
        if (ArmCondition.EQ) goto B66;
        if (w26 != 0) goto B106;

    B66:
        if (x0 == 0) goto B117;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if ((w9 & (1UL << 0)) != 0) goto B209;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B209:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B110;
        if ((w8 & (1UL << 0)) == 0) goto B68;
        if (x0 == 0) goto B213;
        _ = UserMissionStatus.IsReceived;
        if ((w0 & (1UL << 0)) == 0) goto B84;
        if (x0 == 0) goto B112;
        _ = UserMissionStatus.IsAchieved;
        if ((w0 & (1UL << 0)) == 0) goto B68;
        if (x0 == 0) goto B124;
        UnresolvedCall();
        goto B68;

    B213:
        if (x0 == 0) goto B122;
        UnresolvedCall();
        goto B68;

    B84:
        goto B68;

    B85:

    B86:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 != 0) goto B118;
        // cmp w22, #0xe
        if (ArmCondition.EQ) goto B89;
        if (w22 != 0) goto B106;

    B89:
        if (w8 == 0) goto B92;
        if (x24 != 0) goto B96;
        goto B93;

    B92:
        UnresolvedCall();
        if (x24 != 0) goto B96;

    B93:
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B96:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B99;
        if (x24 != 0) goto B217;
        goto B100;

    B99:
        UnresolvedCall();
        if (x24 != 0) goto B217;

    B100:
        if (w9 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B217:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B119;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B120;
        BeginnerMissionCell.ViewData.SetProgress(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B106:
        return;

    B107:
        UnresolvedCall();
        goto B199;

    B108:
        UnresolvedCall();
        goto B199;

    B109:
        UnresolvedCall();
        goto B199;

    B110:
        UnresolvedCall();
        goto B199;

    B111:
        UnresolvedCall();
        goto B199;

    B112:
        UnresolvedCall();
        goto B199;

    B113:
        UnresolvedCall();
        goto B199;

    B114:
        UnresolvedCall();
        goto B199;

    B115:
        UnresolvedCall();
        goto B199;

    B116:
        UnresolvedCall();
        goto B199;

    B117:
        UnresolvedCall();
        goto B199;

    B118:
        UnresolvedCall();
        goto B199;

    B119:
        UnresolvedCall();
        goto B199;

    B120:
        UnresolvedCall();
        goto B199;

    B121:
        UnresolvedCall();
        goto B199;

    B122:
        UnresolvedCall();
        goto B199;

    B124:
        UnresolvedCall();
        goto B199;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B183;
        goto B183;
        goto B183;
        goto B183;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;
        goto B161;

    B161:
        goto B193;
        goto B175;
        goto B175;
        goto B175;
        goto B183;
        goto B183;
        goto B183;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B183;
        goto B183;

    B175:
        // cmp w24, #1
        if (ArmCondition.NE) goto B178;
        UnresolvedCall();
        UnresolvedCall();
        goto B204;

    B178:
        UnresolvedCall();
        goto B193;
        goto B188;
        goto B188;
        goto B188;
        goto B188;

    B183:
        // cmp w24, #1
        if (ArmCondition.NE) goto B186;
        UnresolvedCall();
        UnresolvedCall();
        goto B86;

    B186:
        UnresolvedCall();
        goto B193;
        goto B188;

    B188:
        // cmp w24, #1
        if (ArmCondition.NE) goto B192;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B56;
        goto B63;

    B192:
        UnresolvedCall();

    B193:
        // cmp w24, #1
        if (ArmCondition.NE) goto B200;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B198;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B197;
        UnresolvedCall();

    B197:
        CP.LogUtility.LogException(/* … */);
        goto B106;

    B198:
        UnresolvedCall();
        UnresolvedCall();

    B199:
        UnresolvedCall();

    B200:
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
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B67:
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
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x21 == 0) goto B10;
        UI.ListView.SetContentPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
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
