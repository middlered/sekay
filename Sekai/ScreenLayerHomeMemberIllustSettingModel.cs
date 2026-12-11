// Sekai.ScreenLayerHomeMemberIllustSettingModel
namespace Sekai;

class ScreenLayerHomeMemberIllustSettingModel
{
    public ScreenLayerHomeMemberIllustSettingModel()
    {
        TailCall(System.Object..ctor);
    }

    private static void AddCardEntries(List<ValueTuple<UserCard, bool>> cardEntries, UserCard userCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B17;
        HomeMemberIllustConstants.HasBeforeTrainingIllust(/* … */);
        if (w0 == 0) goto B8;
        ScreenLayerHomeMemberIllustSettingModel.CreateCardWithDefaultImage(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B8:
        HomeMemberIllustConstants.HasAfterTrainingIllust(/* … */);
        if (w0 == 0) goto B17;
        ScreenLayerHomeMemberIllustSettingModel.CreateCardWithDefaultImage(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        if (x20 == 0) goto B18;
        if (x8 != 0) goto B16;
        if (x21 == 0) goto B18;
        UnresolvedCall();

    B16:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void ClearSlot(int slotIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B8;
        if (x21 == 0) goto B9;
        // cmp w8, w1
        if (ArmCondition.LE) goto B8;
        SlotEditData.CreateEmpty(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B5:
        // cmp w8, w22
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CommitSnapshot()
    {
        if (x8 == 0) goto B9;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B9;
        SlotEditData.Clone(/* … */);
        if (x22 == 0) goto B9;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        // cmp w21, w8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B9:
        UnresolvedCall();

    B10:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Extensions.ApplicationLocalSettingsExtensions.SaveToStorage);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UserCard CopyUserCard(UserCard source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B5;
        return Result();

    B5:
        if (x20 == 0) goto B7;
        UnresolvedCall();
        return Result();

    B7:
        UnresolvedCall();
    }

    private static UserCard CreateCardWithDefaultImage(UserCard source, string defaultImage)
    {
        if (x0 == 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<UserCard>(/* … */);
        if (x8 == 0) goto B8;
        if (x21 != 0) goto B10;
        goto B11;

    B8:
        if (x21 == 0) goto B11;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
    }

    private void CreateMemorializedCellDatas()
    {
        // Generated implementations: 1, 36 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterCardMemorializationMap(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B15;

    B9:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B11:
        if (w8 == 0) goto B37;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B18:
        ScreenLayerHomeMemberIllustSettingModel.AddCardEntries(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B18;

    B19:
        if (x20 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B39;
        goto B23;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B39;

    B23:
        // cmp w21, w8
        if (ArmCondition.GE) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<CardList.CellData>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B26:
        // cmp w21, w8
        if (ArmCondition.HS) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B39;
        // cmp w21, w9
        if (ArmCondition.HS) goto B40;
        if (x8 == 0) goto B39;
        if (x22 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.NE) goto B22;
        goto B22;

    B34:
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public int FindFirstEmptySlotIndex()
    {
        if (x8 == 0) goto B7;

    B2:
        // cmp w19, w9
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B8;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B7:

    B8:
        return Result();
    }

    public int FindSlotIndexByCard(int cardId, bool isTraining)
    {
        if (x8 == 0) goto B14;
        if ((w2 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B4:
        if ((w9 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B6:
        goto B9;

    B7:

    B8:
        if (x8 == 0) goto B15;

    B9:
        // cmp x21, x9
        if (ArmCondition.GE) goto B14;
        if (x9 == 0) goto B8;
        // cmp w10, w19
        if (ArmCondition.NE) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public int FindSlotIndexByCard(int cardId, bool isTraining, bool isAnimated)
    {
        if (x8 == 0) goto B17;
        if ((w2 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B4:
        if ((w9 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B6:
        goto B8;

    B7:
        if (x8 == 0) goto B18;

    B8:
        // cmp x22, x9
        if (ArmCondition.GE) goto B17;
        if (x9 == 0) goto B7;
        // cmp w10, w20
        if (ArmCondition.NE) goto B7;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B18;
        // cmp x22, x9
        if (ArmCondition.HS) goto B19;
        if (x9 == 0) goto B18;
        // cmp w9, w19
        if (ArmCondition.NE) goto B7;
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public bool HasSlotChange()
    {
        if (x8 == 0) goto B8;

    B2:
        // cmp w21, w22
        if (ArmCondition.GE) goto B9;
        if (x9 == 0) goto B8;
        // cmp w21, w10
        if (ArmCondition.HS) goto B10;
        if (x0 == 0) goto B8;
        SlotEditData.Equals(/* … */);
        if (w0 == 0) goto B9;
        if (x8 != 0) goto B2;

    B8:
        UnresolvedCall();

    B9:
        // cmp w21, w22
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool IsCardInSlot(int cardId, bool isTraining)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B7;
        if ((w21 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B7:
        return Result();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public bool IsCardInSlotWithAnimation(int cardId, bool isTraining, bool isAnimated)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        if (x8 == 0) goto B7;
        if ((w21 & (1UL << 0)) == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B7:
        return Result();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private bool IsCardMemorialized(int cardId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterCardMemorializationMap(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.HomeMemberIllustConstants.IsCardMemorialized);

    B5:
        UnresolvedCall();
    }

    public bool IsUnselectedCardBlocked()
    {
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 31)) != 0) goto B4;

    B3:
        return Result();

    B4:

    B5:
        // cmp x20, x9
        if (ArmCondition.GE) goto B3;
        if (x0 == 0) goto B3;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 != 0) goto B5;
        UnresolvedCall();

    B10:
        return Result();
    }

    private void LoadCurrentSlots()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;

    B5:
        // cmp x28, x8
        if (ArmCondition.GE) goto B26;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<SlotEditData>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        goto B13;

    B11:

    B12:
        SlotEditData.CreateEmpty(/* … */);

    B13:
        if (x24 == 0) goto B25;
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B16:
        // cmp x28, x8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        // cmp x28, x9
        if (ArmCondition.HS) goto B30;
        if (x0 == 0) goto B25;
        SlotEditData.Clone(/* … */);
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B23:
        // cmp x28, x8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B25:
        UnresolvedCall();

    B26:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void NormalizeDefaultDisplayIfNoMember()
    {
        _ = ScreenLayerHomeMemberIllustSettingModel.HasAnyMember;
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B2:
        return;
    }

    public void ResetAllSlots()
    {
        if (x22 == 0) goto B7;

    B2:
        // cmp x21, x8
        if (ArmCondition.GE) goto B8;
        SlotEditData.CreateEmpty(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        // cmp x21, x8
        if (ArmCondition.HS) goto B9;
        UnresolvedCall();
        if (x22 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetCard(int slotIndex, int cardId, bool isTraining, bool isAnimated)
    {
        if ((w1 & (1UL << 31)) != 0) goto B19;
        if (x8 == 0) goto B20;
        // cmp w8, w1
        if (ArmCondition.LE) goto B19;
        ScreenLayerHomeMemberIllustSettingModel.IsCardInSlotWithAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B20;
        // cmp w9, w22
        if (ArmCondition.LS) goto B21;
        if (x24 == 0) goto B20;
        if ((w21 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w9, w22
        if (ArmCondition.LS) goto B21;
        if (w21 == 0) goto B17;
        if (w20 == 0) goto B17;
        ScreenLayerHomeMemberIllustSettingModel.IsCardMemorialized(/* … */);

    B17:
        if (x22 == 0) goto B20;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void SetTrainingStatus(int slotIndex, bool isAfter)
    {
        if ((w1 & (1UL << 31)) != 0) goto B18;
        if (x8 == 0) goto B19;
        // cmp w9, w1
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B19;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B19;
        // cmp w9, w19
        if (ArmCondition.LS) goto B20;
        if ((w21 & (1UL << 0)) == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B19;
        // cmp w9, w19
        if (ArmCondition.LS) goto B20;
        if (x8 == 0) goto B19;

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void Setup(int slotCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerHomeMemberIllustSettingModel.LoadCurrentSlots(/* … */);
        TailCall(Sekai.ScreenLayerHomeMemberIllustSettingModel.CreateMemorializedCellDatas);
    }

    public void SwapSlots(int indexA, int indexB)
    {
        if ((w1 & (1UL << 31)) != 0) goto B14;
        if (x24 == 0) goto B15;
        // cmp w8, w2
        if (ArmCondition.LE) goto B14;
        if ((w2 & (1UL << 31)) != 0) goto B14;
        // cmp w8, w1
        if (ArmCondition.LE) goto B14;
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B8:
        // cmp w8, w1
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x19 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B12:
        // cmp w8, w22
        if (ArmCondition.LS) goto B16;
        TailCall(Unresolved);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UserHomeCardSlotRequest[] ToSlotRequests()
    {
        // Generated implementations: 2, 188 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public void ToggleAnimation(int slotIndex)
    {
        if ((w1 & (1UL << 31)) != 0) goto B19;
        if (x8 == 0) goto B20;
        // cmp w9, w1
        if (ArmCondition.LE) goto B19;
        if (x0 == 0) goto B20;
        _ = SlotEditData.IsEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B20;
        // cmp w9, w19
        if (ArmCondition.LS) goto B21;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B20;
        // cmp w9, w19
        if (ArmCondition.LS) goto B21;
        if (x8 == 0) goto B20;
        ScreenLayerHomeMemberIllustSettingModel.IsCardMemorialized(/* … */);
        if (w0 == 0) goto B19;
        if (x8 == 0) goto B20;
        // cmp w9, w19
        if (ArmCondition.LS) goto B21;
        if (x8 == 0) goto B20;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public int get_EditingSlotIndex()
    {
        return Result();
    }

    public bool get_HasAnyMember()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public bool get_HasAnyMemorializedCell()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public bool get_IsDefaultDisplay()
    {
        return Result();
    }

    public bool get_IsReorderMode()
    {
        return Result();
    }

    public CardList.CellData[] get_MemorializedCellDatas()
    {
        return Result();
    }

    public SlotEditData[] get_Slots()
    {
        return Result();
    }

    private static string get_SpecialTrainingStatusAfter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static string get_SpecialTrainingStatusBefore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public void set_EditingSlotIndex(int value)
    {
        return;
    }

    public void set_IsDefaultDisplay(bool value)
    {
        return;
    }

    public void set_IsReorderMode(bool value)
    {
        return;
    }

    private void set_MemorializedCellDatas(CardList.CellData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_Slots(SlotEditData[] value)
    {
        TailCall(Unresolved);
    }

}
