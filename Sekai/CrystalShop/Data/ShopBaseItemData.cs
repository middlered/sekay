// Sekai.CrystalShop.Data.ShopBaseItemData
namespace Sekai.CrystalShop.Data;

class ShopBaseItemData
{
    protected ShopBaseItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    protected void AppendCostumeDataToCheckList(MasterResourceBox box)
    {
        // Generated implementations: 4, 384 bytes total.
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
        if (x20 == 0) goto B112;
        MasterResourceBox.IsCostumeDetails(/* … */);
        if (w0 == 0) goto B112;
        if (x21 == 0) goto B121;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);

    B8:
        if (w8 == 0) goto B151;

    B150:
        if (x1 != 0) goto B153;
        goto B13;

    B11:
        if (w8 != 0) goto B150;

    B151:
        UnresolvedCall();
        if (x1 != 0) goto B153;

    B13:
        if (w9 != 0) goto B152;
        UnresolvedCall();

    B152:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B153:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B156;
        if (x1 == 0) goto B157;

    B155:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B159;
        goto B121;

    B156:
        UnresolvedCall();
        if (x1 != 0) goto B155;

    B157:
        if (w9 != 0) goto B158;
        UnresolvedCall();

    B158:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B121;

    B159:
        if (x9 == 0) goto B160;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B160:
        UnresolvedCall();
        goto B161;

    B29:

    B161:
        CallIndirect(x9);

    B31:
        if (x21 == 0) goto B113;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x21 == 0) goto B114;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B49;
        UnresolvedCall();
        CallConstructor<ResourceBoxDetail>(/* … */);
        if (x22 == 0) goto B118;

    B49:
        if (x21 == 0) goto B115;
        UnresolvedCall();
        goto B31;

    B51:
        if (x22 == 0) goto B59;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x21 != 0) goto B122;
        if (w8 == 0) goto B63;
        if (x21 != 0) goto B67;
        goto B64;

    B63:
        UnresolvedCall();
        if (x21 != 0) goto B67;

    B64:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B70;
        if (x21 != 0) goto B74;
        goto B71;

    B70:
        UnresolvedCall();
        if (x21 != 0) goto B74;

    B71:
        if (w9 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B74:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B121;
        if (x9 == 0) goto B163;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B165;
        if (ArmCondition.NE) goto B77;

    B163:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B82;
        goto B102;

    B165:
        CallIndirect(x9);
        if (x0 == 0) goto B102;

    B82:

    B83:
        if (x9 == 0) goto B87;

    B85:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B85;

    B87:
        UnresolvedCall();
        goto B89;

    B88:

    B89:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B103;
        if (x20 == 0) goto B116;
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
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B100;
        UnresolvedCall();
        CallConstructor<ResourceBoxDetail>(/* … */);
        if (x21 == 0) goto B119;

    B100:
        if (x20 == 0) goto B117;
        UnresolvedCall();
        if (x20 != 0) goto B83;

    B102:
        UnresolvedCall();
        goto B120;

    B103:
        if (x20 == 0) goto B111;

    B104:
        if (x9 == 0) goto B108;

    B106:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B109;
        if (ArmCondition.NE) goto B106;

    B108:
        UnresolvedCall();
        goto B110;

    B109:

    B110:
        CallIndirect(x8);

    B111:
        if (x19 != 0) goto B123;

    B112:
        return;

    B113:
        UnresolvedCall();
        goto B120;

    B114:
        UnresolvedCall();
        goto B120;

    B115:
        UnresolvedCall();
        goto B120;

    B116:
        UnresolvedCall();
        goto B120;

    B117:
        UnresolvedCall();
        goto B120;

    B118:
        UnresolvedCall();
        goto B120;

    B119:
        UnresolvedCall();

    B120:

    B121:
        UnresolvedCall();

    B122:
        UnresolvedCall();

    B123:
        UnresolvedCall();
        goto B139;
        goto B144;
        goto B139;
        goto B144;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B139;
        goto B139;
        goto B144;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B143;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B104;
        goto B111;

    B143:
        UnresolvedCall();
        goto B149;

    B144:
        // cmp w1, #1
        if (ArmCondition.NE) goto B148;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B52;
        goto B59;

    B148:
        UnresolvedCall();

    B149:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected static void CommonBillingSetting(ref ShopBaseItemData.Setting setting, MasterBillingShopItem masterItem, MasterBiilingProduct product, UserShopItemData item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x22 == 0) goto B28;
        if (x23 == 0) goto B28;
        CrystalShop.Data.ShopBaseItemData.GeTermProductWebPaymentState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterBillingShopItemExchangeCost(/* … */);
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B28;
        // cmp w9, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        if (x19 == 0) goto B28;
        if (w8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = ChargedCurrency.Total;

    B19:
        return;

    B20:
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        return;

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        return;

    B28:
        UnresolvedCall();
    }

    protected void CommonBillingSetting(ref ShopBaseItemData.Setting setting, MasterBillingShopItemGroup itemGroup)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = MasterBillingShopItemGroup.GetMasterBillingShopItems;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    protected bool ExistFigureSetting(ref ShopBaseItemData.Setting.PackDetailSetting packDetailSetting, ResourceBoxDetail detail)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Exists(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterCostume3D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B16;
        _ = MasterGameCharacter.Figure;
        if (x19 == 0) goto B16;

    B14:

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static ShopBaseItemData.Setting.TermProductWebPaymentStateType GeTermProductWebPaymentState(UserShopItemData item)
    {
        if (x0 == 0) goto B26;
        // cmp w9, #6
        if (ArmCondition.LE) goto B22;
        // cmp w9, #7
        if (ArmCondition.EQ) goto B5;
        // cmp w9, #8
        if (ArmCondition.EQ) goto B24;
        // cmp w9, #9
        if (ArmCondition.NE) goto B25;
        // cmp w8, #6
        if (ArmCondition.HS) goto B13;
        goto B12;

    B22:
        // cmp w9, #4
        if (ArmCondition.EQ) goto B10;
        // cmp w9, #6
        if (ArmCondition.NE) goto B25;
        // cmp w8, #5
        if (ArmCondition.HS) goto B13;
        goto B12;

    B5:
        // cmp w8, #6
        if (ArmCondition.HS) goto B13;
        goto B12;

    B24:
        // cmp w8, #0x11
        // cmp w8, #0x10
        return Result();

    B10:
        // cmp w8, #6
        if (ArmCondition.HS) goto B13;

    B12:

    B25:
        return Result();

    B13:
        return Result();

    B26:
        UnresolvedCall();
    }

    private static ShopBaseItemData.Setting.TermProductWebPaymentStateType GetColorfulPassWebPaymentState(UserShopItemData item)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #4
        if (ArmCondition.HI) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static ShopBaseItemData.Setting.TermProductWebPaymentStateType GetMissionPassSetWebPaymentState(UserShopItemData item)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #5
        if (ArmCondition.HI) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static ShopBaseItemData.Setting.TermProductWebPaymentStateType GetMysekaiColorfulPassWebPaymentState(UserShopItemData item)
    {
        if (x0 == 0) goto B5;
        // cmp w8, #0x11
        // cmp w8, #0x10
        return Result();

    B5:
        UnresolvedCall();
    }

    private static ShopBaseItemData.Setting.TermProductWebPaymentStateType GetMysekaiMissionPassWebPaymentState(UserShopItemData item)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #5
        if (ArmCondition.HI) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static ShopBaseItemData.Setting.TermProductWebPaymentStateType GetPremiumMissionPassWebPaymentState(UserShopItemData item)
    {
        if (x0 == 0) goto B8;
        // cmp w8, #5
        if (ArmCondition.HI) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public virtual ShopBaseItemData.Setting ReReflectDataCreate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public virtual UserColorfulPassReceiveResponse get_ColorfulPassResponse()
    {
        return Result();
    }

    public virtual void set_ColorfulPassResponse(UserColorfulPassReceiveResponse value)
    {
        TailCall(Unresolved);
    }

}
