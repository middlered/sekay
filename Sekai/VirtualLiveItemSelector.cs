// Sekai.VirtualLiveItemSelector
namespace Sekai;

class VirtualLiveItemSelector
{
    public VirtualLiveItemSelector()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        Core.VirtualLive.VirtualLiveItemMessageDialog.CloseDialog(/* … */);
        TailCall(Sekai.VirtualLiveSelectorBase.Close);

    B2:
        UnresolvedCall();
    }

    protected override void CreateCellList()
    {
        // Generated implementations: 14, 1576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B200;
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

    B200:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B188;
        UnresolvedCall();
        if (x8 != 0) goto B202;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B202:
        VirtualLiveItemSelector.UpdateAllTabCellDataList(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B206;
        if (w8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B75;
        if (w8 == 0) goto B214;
        if (x22 != 0) goto B30;
        goto B27;

    B206:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B211;
        // cmp w8, #3
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        VirtualLiveItemSelector.CreateMessageItemHistory(/* … */);
        if (x21 == 0) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B123;
        if (x8 == 0) goto B124;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B65;

    B20:
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B224;
        if (x22 != 0) goto B70;
        goto B67;

    B23:
        if (w8 == 0) goto B216;
        if (x22 != 0) goto B37;
        goto B34;

    B211:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UsageHistoryData.LoadFromStorage(/* … */);
        if (x21 == 0) goto B121;
        UnresolvedCall();
        if (x22 == 0) goto B122;
        if (x8 != 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B75;

    B214:
        UnresolvedCall();
        if (x22 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B218;
        if (x22 != 0) goto B44;
        goto B41;

    B216:
        UnresolvedCall();
        if (x22 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B220;
        if (x22 != 0) goto B51;
        goto B48;

    B218:
        UnresolvedCall();
        if (x22 != 0) goto B44;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B222;
        if (x22 != 0) goto B58;
        goto B55;

    B220:
        UnresolvedCall();
        if (x22 != 0) goto B51;

    B48:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B223;
        if (x22 != 0) goto B63;
        goto B60;

    B222:
        UnresolvedCall();
        if (x22 != 0) goto B58;

    B55:
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B58:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B75;

    B223:
        UnresolvedCall();
        if (x22 != 0) goto B63;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B75;

    B64:
        if (x0 != 0) goto B20;

    B65:
        UnresolvedCall();
        goto B190;

    B224:
        UnresolvedCall();
        if (x22 != 0) goto B70;

    B67:
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B70:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B125;
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;

    B225:
        VirtualLiveItemSelector.CreateMessageItem(/* … */);
        if (x22 == 0) goto B118;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B225;

    B75:
        if (x8 == 0) goto B188;

    B76:
        // cmp w8, #2
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B188;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B79:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B231;
        if ((w9 & (1UL << 0)) != 0) goto B228;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B84;
        goto B85;

    B228:
        if ((w9 & (1UL << 0)) != 0) goto B85;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        MasterDataManager.ExistsGameCharacterUnit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B116;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B117;
        _ = MasterGameCharacterUnit.UnitType;
        if (x23 == 0) goto B115;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        _ = MasterGameCharacterUnit.UnitType;
        if (x23 == 0) goto B119;
        UnresolvedCall();
        goto B79;

    B231:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B232:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B188;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B97;
        // cmp w12, w11
        if (ArmCondition.HS) goto B100;

    B97:
        if (w8 == 0) goto B101;

    B98:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B239;
        goto B113;

    B100:
        // cmp x10, x9
        if (w8 != 0) goto B98;

    B101:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B113;

    B239:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B188;
        if (x8 == 0) goto B113;
        if (x8 == 0) goto B113;
        if (x20 == 0) goto B188;
        if (x0 == 0) goto B188;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B113;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B113:
        return;

    B114:
        UnresolvedCall();
        goto B190;

    B115:
        UnresolvedCall();
        goto B190;

    B116:
        UnresolvedCall();
        goto B190;

    B117:
        UnresolvedCall();
        goto B190;

    B118:
        UnresolvedCall();
        goto B190;

    B119:
        UnresolvedCall();
        goto B190;

    B120:
        UnresolvedCall();
        goto B190;

    B121:
        UnresolvedCall();
        goto B190;

    B122:
        UnresolvedCall();
        goto B190;

    B123:
        UnresolvedCall();
        goto B190;

    B124:
        UnresolvedCall();
        goto B190;

    B125:
        UnresolvedCall();
        goto B190;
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
        goto B237;
        goto B183;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;
        goto B237;

    B183:
        // cmp w1, #1
        if (ArmCondition.NE) goto B199;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B189;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B187;
        UnresolvedCall();

    B187:
        UnityEngine.Debug.LogError(/* … */);
        if (x8 != 0) goto B76;

    B188:
        UnresolvedCall();

    B189:
        UnresolvedCall();
        UnresolvedCall();

    B190:
        UnresolvedCall();
        goto B199;
        goto B237;
        goto B237;
        goto B237;
        goto B237;

    B237:
        // cmp w1, #1
        if (ArmCondition.NE) goto B198;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B232;
        UnresolvedCall();

    B198:
        UnresolvedCall();

    B199:
        UnresolvedCall();
        UnresolvedCall();
    }

    private VirtualLiveItemCellViewData CreateMessageItem(MasterVirtualLiveCheerMessage message)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterVirtualItem>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Enum.GetName(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x9 == 0) goto B32;
        if (x9 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.ExistsVirtualLiveCheerMessageRelation(/* … */);
        if (w0 == 0) goto B22;
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;

    B22:
        if (x8 == 0) goto B32;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B35;
        if (w9 != 0) goto B34;

    B34:
        VirtualLiveItemSelector.GetCellData(/* … */);
        if (x0 != 0) goto B38;
        goto B39;

    B35:
        VirtualLiveItemSelector.GetCellData(/* … */);
        if (x0 != 0) goto B38;

    B39:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        return Result();

    B32:
        UnresolvedCall();
    }

    private VirtualLiveItemCellViewData CreateMessageItemHistory()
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

    B2:
        UnresolvedCall();
        CallConstructor<MasterVirtualItem>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetName(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B12;
        if (x0 != 0) goto B67;
        goto B43;

    B12:
        if (x0 == 0) goto B43;

    B67:
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        VirtualLiveItemSelector.GetMinCheerMessageCost(/* … */);
        VirtualLiveItemSelector.GetMinCheerMessageCost(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();

    B43:
        UnresolvedCall();
    }

    private VirtualLiveItemCellViewData GetCellData(MasterVirtualItem itemMaster)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B16;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B29;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        _ = MasterVirtualItem.VirtualItemLabelType;
        _ = MasterVirtualItem.VirtualItemLabelType;
        // cmp w21, w0
        if (ArmCondition.NE) goto B5;
        goto B18;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B21;

    B17:

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B28;

    B27:
        UnresolvedCall();
        goto B31;

    B28:
        if (x8 != 0) goto B30;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B42;
        goto B19;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override int GetCellNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private MasterVirtualLiveCheerMessage GetMasterFromQuantity(int quantity, CheerMessageResourceType resourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B8;
        goto B21;

    B7:
        if (x0 == 0) goto B21;

    B8:
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B11:
        if (x23 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        ColorfulPassUtility.GetVirtualLiveCheerMessageCost(/* … */);
        // cmp w9, w19
        // ccmp w0, w20, #0, eq
        // ccmp w8, w20, #8, le
        if (ArmCondition.LT) goto B18;
        goto B20;

    B17:
        // cmp w9, w19
        // ccmp w0, w20, #0, eq
        // ccmp w8, w20, #8, le
        if (ArmCondition.GE) goto B20;

    B18:
        // cmp w24, w8
        if (ArmCondition.LT) goto B11;

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private static int GetMinCheerMessageCost(MasterVirtualLiveCheerMessage[] masterCheerMessages, CheerMessageResourceType resourceType)
    {
        // Generated implementations: 2, 60 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    protected override void Hide(Action onCompleted)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B13:
        UnresolvedCall();
    }

    public void OnChangeAppearanceCharacters(int[] characterIds)
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x21 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x22 == 0) goto B21;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);

    B9:
        // cmp w8, #1
        if (ArmCondition.GE) goto B12;
        goto B15;

    B11:
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B12:

    B13:
        if (x0 == 0) goto B21;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B13;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendCallback(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void OnChangeCurrency()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IsEnabled;
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return;

    B20:
        // cmp w8, #0
        VirtualLiveItemSelector.UpdateCurrencyObjects(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        Core.VirtualLive.VirtualLiveController.GetCurrencyCache(/* … */);
        if (x0 == 0) goto B14;
        Core.VirtualLive.VirtualLiveItemMessageDialog.UpdateDialog(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.VirtualLiveItemSelector.OnExcuteAllCell);

    B14:
        UnresolvedCall();
    }

    private void OnClickCell(VirtualLiveItemCellViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B20;
        _ = MasterVirtualItem.VirtualItemLabelType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B20;
        VirtualLiveItemSelector.UseMessageItem(/* … */);
        return;

    B8:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.ExistsVirtualItemRelation(/* … */);
        if (w0 == 0) goto B19;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TimeUtility.GetCurrentTimestamp(/* … */);
        VirtualLiveItemCellViewData.AddStartTempLimitTimestamp(/* … */);

    B19:
        VirtualLiveItemSelector.UseItem(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void OnClickFilterToggle()
    {
        if (x8 == 0) goto B3;
        // cmp w8, #2
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B16;

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickfilterTutorialCloseButton()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        TailCall(Sekai.VirtualLiveItemSelector.UnloadOverrideCostIcons);
    }

    private void OnExcuteAllCell(Action<ListViewItem, int> onExcuteAllCell)
    {
        if (x0 == 0) goto B7;
        UI.ListView.OnExcuteAllCell(/* … */);
        // cmp w8, #3
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B8;

    B5:
        // cmp x21, x9
        if (ArmCondition.GE) goto B9;
        CallIndirect(x8);
        if (x8 != 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        // cmp w8, #0
        if (ArmCondition.GT) goto B7;

    B9:
        return;
    }

    protected override void OnInstantiateCell(ListViewItem item)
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

    public void OnRejectedItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    protected override void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B44:
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x25 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = MasterVirtualItem.VirtualItemLabelType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w23, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.ExistsVirtualLiveCheerMessageRelation(/* … */);
        goto B23;

    B18:
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (x9 == 0) goto B37;
        if (x0 == 0) goto B37;
        MasterDataManager.ExistsVirtualItemRelation(/* … */);

    B23:
        // cmp w0, #0

    B24:
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B37;
        VirtualLiveItemCell.Setup(/* … */);
        if (x0 == 0) goto B37;
        Core.VirtualLive.VirtualLiveItemMessageDialog.IsSelectedMessageQuantity(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B36;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B36;
        if (x0 == 0) goto B37;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B37;
        UI.CustomButton.ShowCover(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    private void OnTabSelectIndexChanged(int index)
    {
        // cmp w1, #3
        if (ArmCondition.HI) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B13;
        // cmp w20, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        // cmp w20, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B9;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        goto B12;

    B9:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        // cmp w8, #0

    B12:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
    }

    private void OnUpdateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B35;
        // cmp w11, w10
        if (ArmCondition.LO) goto B35;
        // cmp x9, x8
        if (ArmCondition.NE) goto B35;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        _ = MasterVirtualItem.VirtualItemLabelType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w21, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.ExistsVirtualLiveCheerMessageRelation(/* … */);
        goto B23;

    B17:
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (x9 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.ExistsVirtualItemRelation(/* … */);

    B23:
        // cmp w0, #0

    B38:
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        Core.VirtualLive.VirtualLiveItemMessageDialog.IsSelectedMessageQuantity(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B34;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B34;
        if (x0 == 0) goto B35;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B35;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public override void Open()
    {
        VirtualLiveSelectorBase.Open(/* … */);
        if (x0 == 0) goto B2;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);
        TailCall(Sekai.VirtualLiveItemSelector.UpdateCurrencyObjects);

    B2:
        UnresolvedCall();
    }

    protected override void RefreshList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        goto B21;

    B20:
        CallIndirect(x9);
        if (x8 == 0) goto B18;

    B21:
        // cmp x20, x9
        if (ArmCondition.GE) goto B16;
        if (x9 == 0) goto B18;
        // cmp x20, x9
        if (ArmCondition.LT) goto B20;
        if (x1 == 0) goto B18;
        // cmp w11, w10
        if (ArmCondition.LO) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        VirtualLiveIMessageCell.SetDisable(/* … */);
        if (x8 != 0) goto B21;

    B18:
        UnresolvedCall();

    B23:
        VirtualLiveSelectorBase.RefreshList(/* … */);

    B16:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B18;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);
    }

    public void SetController(VirtualLiveController controller)
    {
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IsEnabled;
        // cmp w0, #0
        TailCall(Sekai.VirtualLiveItemSelector.UpdateHaveCurrencyTexts);

    B7:
        UnresolvedCall();
    }

    public void SetPublishedVirtualItems(MasterVirtualItem[] masterVirtualItems)
    {
        // Generated implementations: 2, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallIndirect(x9);
        if (w8 == 0) goto B28;
        if (x21 == 0) goto B8;

    B27:
        if (x20 != 0) goto B11;
        goto B24;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B27;

    B8:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B24;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (w8 == 0) goto B15;
        if (x21 == 0) goto B16;

    B13:
        if (x20 != 0) goto B19;
        goto B24;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B24;

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x25 != 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        UI.UIPartsTabGroup.SetSelectedIndex(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        VirtualLiveSelectorBase.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UI.UIPartsTabGroup.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IsEnabled;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        Core.VirtualLive.VirtualLiveItemMessageDialog.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (x20 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        CallIndirect(x9);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B10:
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B30;
        if (w1 == 0) goto B20;
        if (w8 == 0) goto B21;

    B16:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        goto B42;

    B20:
        if (w8 != 0) goto B16;

    B21:
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B30;

    B42:
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        VirtualLiveItemSelector.UpdateCurrencyObjects(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B30:
        UnresolvedCall();
    }

    private void SetupOverrideCostIcon(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w20 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IconAssetbundleName;
        if (x19 != 0) goto B12;

    B10:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B10;

    B12:
        TailCall(Sekai.UIPartsVirtualLiveOverrideCostIcon.Setup);
    }

    protected override void Show(Action onCompleted)
    {
        // Generated implementations: 2, 200 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.InsertCallback(/* … */);

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B29;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B29:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOSizeDelta(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.VirtualLiveItemSelector.OnExcuteAllCell);

    B21:
        UnresolvedCall();
    }

    private void UnloadOverrideCostIcons()
    {
        // Generated implementations: 1, 272 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B35;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B6:
        if (w9 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B8:
        if (w8 == 0) goto B15;

    B9:
        if (x21 == 0) goto B16;

    B10:
        VirtualLiveItemSelector.OnExcuteAllCell(/* … */);
        if (x22 != 0) goto B19;
        goto B36;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B13:
        if (x0 == 0) goto B36;
        UIPartsVirtualLiveOverrideCostIcon.Unload(/* … */);
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        VirtualLiveItemSelector.OnExcuteAllCell(/* … */);
        if (x22 == 0) goto B36;

    B19:
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        goto B22;

    B21:
        // cmp x23, x8
        if (ArmCondition.GE) goto B35;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B26:
        if (x20 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w8 == 0) goto B32;

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        goto B33;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B33:
        if (x0 == 0) goto B36;
        UIPartsVirtualLiveOverrideCostIcon.Unload(/* … */);
        goto B21;

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    private void UpdateAllTabCellDataList()
    {
        // Generated implementations: 4, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x21 == 0) goto B33;
        if (w8 == 0) goto B21;
        if (x22 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B28;
        if (x22 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x22 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToHashSet<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B34;

    B33:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);

    B34:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B12;
        goto B11;

    B7:
        if (x0 == 0) goto B11;

    B12:
        MasterDataManager.GetMasterVirtualLiveCheerMessageFromType(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B11;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B11:
        UnresolvedCall();
    }

    public void UpdateCoin()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        VirtualLiveItemSelector.UpdateHaveCurrencyTexts(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.VirtualLiveItemSelector.OnExcuteAllCell);
    }

    private void UpdateCurrencyObjects()
    {
        if (x0 == 0) goto B5;
        // cmp w20, #3
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w20, #3
        UnityEngine.GameObject.SetActive(/* … */);
        VirtualLiveItemSelector.SetupOverrideCostIcon(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void UpdateHaveCurrencyTexts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B16;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IsEnabled;
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B16;
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void UseItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        VirtualLiveItemSelector.UpdateHaveCurrencyTexts(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        VirtualLiveItemSelector.OnExcuteAllCell(/* … */);
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        goto B19;
    }

    private void UseMessageItem(int messageLengthLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        if (x0 == 0) goto B24;
        Core.VirtualLive.VirtualLiveController.GetCurrencyCache(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 == 0) goto B10;
        if (x23 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x23 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x23 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        Core.VirtualLive.VirtualLiveItemMessageDialog.OpenDialog(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B24:
        UnresolvedCall();
    }

    private void UseMessageItem(int quantity, string message, bool isAnonymous)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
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

    B33:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        Extensions.VirtualLiveCurrencyTypeExtensions.ToCheerMessageResourceType(/* … */);
        VirtualLiveItemSelector.GetMasterFromQuantity(/* … */);
        if (x23 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B17;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        TimeUtility.GetCurrentTimestamp(/* … */);
        VirtualLiveItemCellViewData.AddStartTempLimitTimestamp(/* … */);

    B17:
        if (x8 == 0) goto B42;
        CallIndirect(x9);

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();

    B44:
        VirtualLiveItemSelector.UpdateHaveCurrencyTexts(/* … */);
        UnresolvedCall();

    B45:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        VirtualLiveItemSelector.OnExcuteAllCell(/* … */);
        return;

    B20:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (w8 == 0) goto B39;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B39:
        UnresolvedCall();
        goto B37;

    B46:
        if (x8 == 0) goto B48;
        CallIndirect(x9);

    B48:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();

    B50:
        VirtualLiveItemSelector.UpdateHaveCurrencyTexts(/* … */);
        UnresolvedCall();
        goto B45;

    B32:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
