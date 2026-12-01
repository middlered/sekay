// Sekai.CrystalShop.SelectCostumeColorCell
namespace Sekai.CrystalShop;

class SelectCostumeColorCell
{
    public SelectCostumeColorCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public void Setup(ShopBaseItemData.Setting data, int index, bool isSelected)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        if (x0 == 0) goto B107;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x19 == 0) goto B107;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B6:
        // cmp w20, w8
        if (ArmCondition.HS) goto B108;
        if (x0 == 0) goto B107;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B107;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;

    B10:
        if (x19 == 0) goto B107;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B13:
        // cmp w20, w8
        if (ArmCondition.HS) goto B108;
        if (x0 == 0) goto B107;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B107;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B13;

    B17:
        if (x19 == 0) goto B107;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;

    B20:
        // cmp w20, w8
        if (ArmCondition.HS) goto B108;
        if (x0 == 0) goto B107;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B20;

    B23:
        if (x19 == 0) goto B107;
        // cmp w8, #1
        if (ArmCondition.LT) goto B170;

    B26:
        // cmp w20, w8
        if (ArmCondition.HS) goto B108;
        if (x0 == 0) goto B107;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B26;
        if (x19 != 0) goto B32;
        goto B107;

    B170:
        if (x19 == 0) goto B107;

    B32:
        if (x0 == 0) goto B107;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B107;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B107;
        MasterDataManager.GetMasterBillingShopItemGroup(/* … */);
        if (x0 == 0) goto B107;
        _ = MasterBillingShopItemGroup.GetMasterBillingShopItems;
        if (x0 == 0) goto B107;
        // cmp w8, w21
        if (ArmCondition.LS) goto B108;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B107;
        if (x0 == 0) goto B107;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B107;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x22 != 0) goto B47;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B107;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B175:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B176;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B176:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B115;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B116;
        if (x0 == 0) goto B113;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B114;
        // cmp w8, #2
        if (ArmCondition.NE) goto B105;
        // cmp w8, #4
        if (ArmCondition.NE) goto B64;
        if (x21 == 0) goto B120;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B175;
        UnresolvedCall();
        goto B178;

    B64:
        if (x22 == 0) goto B119;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B175;
        UnresolvedCall();

    B178:
        // cmp w8, #4
        if (x20 == 0) goto B121;
        if (x27 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B187;
        goto B182;

    B181:
        // cmp w28, w8
        if (ArmCondition.GE) goto B187;

    B182:
        // cmp w28, w8
        if (ArmCondition.HS) goto B111;
        if (x25 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B110;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B86;
        // cmp w28, w8
        if (ArmCondition.GE) goto B181;
        if (x0 == 0) goto B112;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B181;
        // cmp w28, w8
        if (ArmCondition.HS) goto B117;
        if (x0 == 0) goto B118;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B181;

    B82:
        // cmp w8, #1
        if (ArmCondition.LT) goto B187;
        if (x25 == 0) goto B109;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B110;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B125;

    B86:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B124;
        UnityEngine.GameObject.SetActive(/* … */);
        UIPartsIcon.Setup(/* … */);

    B187:
        // cmp w9, #1
        if (ArmCondition.NE) goto B93;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B122;
        CallIndirect(x9);
        goto B175;

    B93:
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x23 == 0) goto B123;
        CallIndirect(x9);
        goto B175;

    B97:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B188:
        if (x19 == 0) goto B107;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B107;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B107;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        if (x8 == 0) goto B107;
        if (x0 == 0) goto B107;
        // cmp w19, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B107;
        // cmp w19, #2
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B106;

    B105:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B106:
        return;

    B107:
        UnresolvedCall();

    B108:
        UnresolvedCall();

    B109:
        UnresolvedCall();
        goto B126;

    B110:
        UnresolvedCall();
        goto B126;

    B111:
        UnresolvedCall();
        goto B126;

    B112:
        UnresolvedCall();
        goto B126;

    B113:
        UnresolvedCall();
        goto B126;

    B114:
        UnresolvedCall();
        goto B126;

    B115:
        UnresolvedCall();
        goto B126;

    B116:
        UnresolvedCall();
        goto B126;

    B117:
        UnresolvedCall();
        goto B126;

    B118:
        UnresolvedCall();
        goto B126;

    B119:
        UnresolvedCall();
        goto B126;

    B120:
        UnresolvedCall();
        goto B126;

    B121:
        UnresolvedCall();
        goto B126;

    B122:
        UnresolvedCall();
        goto B126;

    B123:
        UnresolvedCall();
        goto B126;

    B124:
        UnresolvedCall();
        goto B126;

    B125:
        UnresolvedCall();

    B126:
        goto B164;
        goto B164;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B164;
        goto B191;
        goto B164;
        goto B191;
        goto B164;
        goto B191;
        goto B164;
        goto B164;
        goto B164;
        goto B191;
        goto B191;
        goto B164;
        goto B191;
        goto B191;
        goto B164;
        goto B164;
        goto B191;
        goto B191;
        goto B191;
        goto B191;
        goto B164;
        goto B191;
        goto B191;
        goto B191;
        goto B164;
        goto B164;
        goto B191;
        goto B191;
        goto B191;
        goto B191;

    B191:

    B164:
        // cmp w1, #1
        if (ArmCondition.NE) goto B194;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B188;
        UnresolvedCall();

    B194:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
