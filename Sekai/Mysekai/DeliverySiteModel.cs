// Sekai.Mysekai.DeliverySiteModel
namespace Sekai.Mysekai;

class DeliverySiteModel
{
    public DeliverySiteModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        TailCall(System.Object..ctor);
    }

    public void AddDropItem(int birthdayPartyId, MysekaiDropItemModel itemModel, bool isSynchronized)
    {
        Mysekai.DeliverySiteModel.GetBirthdayPartySiteData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BirthdayPartySiteData.AddDropItem);

    B2:
        return;
    }

    public void AddGatherStack(MysekaiDropItemModel gatherItemModel)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void CalculateDeliveryData(int birthdayDeliveryId, float deltaTime)
    {
        Mysekai.DeliverySiteModel.GetBirthdayPartySiteData(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        TailCall(Sekai.Mysekai.BirthdayPartySiteData.CalculateDeliveryData);

    B5:
        return;

    B7:
        TailCall(Sekai.Mysekai.BirthdayPartySiteData.CalculateDeliveryData);
    }

    public void EndDeliveryExecute()
    {
        return;
    }

    public int[] GetBirthdayPartyIdList()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        return Result();
    }

    public BirthdayPartySiteData GetBirthdayPartySiteData(int birthdayDeliveryId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MysekaiDropItemModel GetDropItem(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        Mysekai.BirthdayPartySiteData.GetDropItem(/* … */);
        if (x0 == 0) goto B4;
        goto B27;

    B13:

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B23;
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public float GetFirstAnimationTime()
    {
        return Result();
    }

    public void RemoveDropItem(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        Mysekai.BirthdayPartySiteData.HasDropItem(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        Mysekai.BirthdayPartySiteData.RemoveDropItem(/* … */);

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveGatherStack(MysekaiDropItemModel gatherItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    public void SetCurrentDeliveryActionState(DeliveryActionStateType state)
    {
        return;
    }

    public void SetExecuteDeliveryData()
    {
        return;
    }

    public void SetupDeliveryData(MasterBirthdayParty[] masterBirthdayParties)
    {
        // Generated implementations: 3, 372 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);

    B6:
        if (x24 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B11;

    B10:
        // cmp x25, x8
        if (ArmCondition.GE) goto B16;

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x25, x8
        if (ArmCondition.HS) goto B21;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<Mysekai.BirthdayPartySiteData>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        goto B10;

    B16:
        _ = ClientConfig.Mysekai.MinBirthdayDeliveryCostCountPerSecond;
        _ = ClientConfig.Mysekai.MaxBirthdayDeliveryCostCountPerSecond;
        _ = ClientConfig.Mysekai.BirthdayDeliveryCostCountAcceleration;
        _ = ClientConfig.Mysekai.BirthdayDeliveryStartWaitFrame;
        return;

    B17:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void StartDeliveryExecute()
    {
        return;
    }

    public void UpdateDeliveryCostCountPerSecond(float deltaTime)
    {
        // fcmp s2, s1
        if (ArmCondition.GE) goto B2;
        // fcmp s0, s1

    B2:
        return;
    }

    public void UpdateSynchronizedData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        Mysekai.BirthdayPartySiteData.UpdateSynchronizedData(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public float get_BirthdayDeliveryStartWaitTime()
    {
        return Result();
    }

    public IReadOnlyList<BirthdayPartySiteData> get_BirthdayPartySiteDataList()
    {
        return Result();
    }

    public DeliveryActionStateType get_CurrentDeliveryActionState()
    {
        return Result();
    }

    public float get_CurrentDeliveryCostCountPerSecond()
    {
        return Result();
    }

    public IReadOnlyList<MysekaiDropItemModel> get_GatherDropItemStackList()
    {
        return Result();
    }

    public bool get_IsEnableDelivery()
    {
        return Result();
    }

    public bool get_IsExecuteDelivery()
    {
        return Result();
    }

    private void set_BirthdayDeliveryStartWaitTime(float value)
    {
        return;
    }

    public void set_CurrentDeliveryCostCountPerSecond(float value)
    {
        return;
    }

    private void set_IsEnableDelivery(bool value)
    {
        return;
    }

    public void set_IsExecuteDelivery(bool value)
    {
        return;
    }

}
