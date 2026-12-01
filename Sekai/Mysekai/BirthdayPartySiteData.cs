// Sekai.Mysekai.BirthdayPartySiteData
namespace Sekai.Mysekai;

class BirthdayPartySiteData
{
    public BirthdayPartySiteData(MasterBirthdayParty master)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterBirthdayPartyDeliveryPointBonusesByPartyId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x21 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B9;

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B13;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B26;
        if (x0 == 0) goto B26;
        UserDataManager.GetCard(/* … */);
        if (x0 == 0) goto B8;
        goto B8;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        UserDataManager.GetUserBirthdayParty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterBirthdayPartyDeliveryRewardsByPartyId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B22;

    B20:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B26;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B26:
        UnresolvedCall();
    }

    public void AddDropItem(MysekaiDropItemModel itemModel, bool isSynchronized)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x1 == 0) goto B6;
        if (w20 == 0) goto B7;
        if (x0 != 0) goto B13;

    B5:
        UnresolvedCall();

    B6:
        return;

    B7:
        if (x0 == 0) goto B5;

    B13:
        TailCall(Unresolved);
    }

    public void CalculateDeliveryData(int predicateAddCostCount)
    {
        // cmp w1, w8
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B7;

    B3:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B8;

    B4:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;
        goto B10;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B4;

    B8:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B12;

    B10:
        // tst x8, #1
        goto B19;

    B11:
        goto B19;

    B12:

    B19:
        // fcmp d0, d1

    B20:
        return;
    }

    public void ChangeDropItemRangeData(float baseAngle)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.BirthdayPartySiteData.UpdateDropItemRangeData);

    B5:
        UnresolvedCall();
    }

    public MysekaiDropItemModel GetDropItem(MysekaiUniqueID uid)
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool HasDropItem(MysekaiUniqueID uid)
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public void RemoveDropItem(MysekaiUniqueID uid)
    {
        // Generated implementations: 2, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll);

    B6:
        UnresolvedCall();
    }

    public void UpdateDropItemRangeData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, #0
        if (ArmCondition.LE) goto B7;
        if (x10 == 0) goto B9;
        if (x8 == 0) goto B9;
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;

    B7:
        if (x8 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public void UpdateSynchronizedData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UserDataManager.GetUserBirthdayParty(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;

    B7:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B14;
        System.Array.Clear(/* … */);
        goto B14;

    B13:

    B14:
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B23:
        UnresolvedCall();
    }

    public int get_BirthdayDeliveryId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_CanDelivery()
    {
        // cmp w8, #0
        return Result();
    }

    public int get_CurrentCostItemQuantity()
    {
        return Result();
    }

    public int get_CurrentDeliveryPoint()
    {
        return Result();
    }

    public int get_DropCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public DeliverySiteDropRangeData get_DropRangeData()
    {
        return Result();
    }

    public bool get_IsWithinDropItemLimit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x9 == 0) goto B5;
        // cmp w8, w9
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_MaxDropItemCount()
    {
        return Result();
    }

    public int get_SynchronizedDeliveryPoint()
    {
        return Result();
    }

    public int get_TotalDropMysekaiMaterialCount()
    {
        return Result();
    }

    public int get_UnsynchronizedCostMaterialQuantity()
    {
        return Result();
    }

    public int get_UnsynchronizedDeliveryPoint()
    {
        return Result();
    }

    public UserBirthdayParty get_UserBirthdayParty()
    {
        return Result();
    }

    private void set_DropRangeData(DeliverySiteDropRangeData value)
    {
        TailCall(Unresolved);
    }

    private void set_MaxDropItemCount(int value)
    {
        return;
    }

    private void set_SynchronizedDeliveryPoint(int value)
    {
        return;
    }

    private void set_UnsynchronizedCostMaterialQuantity(int value)
    {
        return;
    }

    private void set_UnsynchronizedDeliveryPoint(int value)
    {
        return;
    }

    private void set_UserBirthdayParty(UserBirthdayParty value)
    {
        TailCall(Unresolved);
    }

}
