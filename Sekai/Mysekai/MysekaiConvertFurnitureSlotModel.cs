// Sekai.Mysekai.MysekaiConvertFurnitureSlotModel
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureSlotModel
{
    public MysekaiConvertFurnitureSlotModel(int slotId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiConvertUtility.IsExtendedSlotByMysekaiColorfulPass(/* … */);
        Mysekai.MysekaiConvertFurnitureSlotModel.SetupSlotState(/* … */);
        Mysekai.MysekaiConvertUtility.IsReleasedShorten(/* … */);
        Mysekai.MysekaiConvertUtility.GetReleasedShortenFixtureLevel(/* … */);
        return Result();
    }

    public Dictionary<int, UserResource[]> GetObtainResourcesDictionary()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B34;
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        System.Math.Min(/* … */);
        if (x0 == 0) goto B36;
        ApiData.UserMysekaiConvertSlot.ConvertObtainResourcesToDictionary(/* … */);
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w9, w8
        if (ArmCondition.GE) goto B8;
        // cmp w8, w21
        if (ArmCondition.GT) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B8;

    B33:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LogErrorOnce(string message, ref bool isLogPrinted)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void SetupConsumedJewelQuantityForShorten()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.TimeSpan.TotalMinutes;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        // fcmp d0, d1
        MasterDataManager.GetMasterConfigToInt(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void SetupInComplete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void SetupInEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B10;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B19;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B22;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B9;
        goto B8;

    B10:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B5;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    private void SetupInLocked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void SetupInProcessing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiConvertFurnitureSlotModel.UpdateInProcessing(/* … */);
        if (w8 == 0) goto B5;
        System.TimeSpan.op_LessThanOrEqual(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        System.TimeSpan.op_LessThanOrEqual(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        return;
    }

    private void SetupInReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void SetupSlotState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        UserDataManager.GetMysekaiConvertSlot(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B21;
        Mysekai.MysekaiConvertUtility.CreateMysekaiConvertItemModel(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.Math.Min(/* … */);
        if (x0 == 0) goto B29;
        ApiData.UserMysekaiConvertSlot.GetObtainResources(/* … */);
        if (x22 == 0) goto B29;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 == 0) goto B29;

    B16:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B27;
        Mysekai.MysekaiConvertFurnitureSlotModel.SetupInProcessing(/* … */);
        goto B27;

    B19:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotModel.LogErrorOnce);

    B20:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotModel.LogErrorOnce);

    B21:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotModel.SetupInEmpty);

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotModel.SetupConsumedJewelQuantityForShorten);

    B28:
        CallIndirect(x8);
        if (x8 != 0) goto B16;

    B29:
        UnresolvedCall();
    }

    private void UpdateInProcessing()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B15;

    B6:
        TimeUtility.MinuteToTimestamp(/* … */);
        if (x8 == 0) goto B15;
        TimeUtility.TimestampToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.DateTime.op_Subtraction(/* … */);
        if (x8 == 0) goto B15;
        // fcmp s0, s1
        // fcmp s0, #0.0
        // cmp x21, #1
        if (ArmCondition.LT) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Math.Min(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void UpdateSlot()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotModel.SetupSlotState);
    }

    public int get_ChoiceId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_ConsumedJewelQuantityForShorten()
    {
        return Result();
    }

    public IMysekaiConvertItemModel get_ConvertItemModel()
    {
        return Result();
    }

    public int get_CurrentCompletedConvertCount()
    {
        return Result();
    }

    public bool get_IsProcessing()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsReceivable()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsReleasedShorten()
    {
        return Result();
    }

    public float get_NormalizedProgressTime()
    {
        return Result();
    }

    public int get_ReceivedCount()
    {
        return Result();
    }

    public int get_ReleasedShortenFixtureLevel()
    {
        return Result();
    }

    public int get_RemainingConvertCount()
    {
        return Result();
    }

    public TimeSpan get_RemainingTimeToCompleteConvert()
    {
        return Result();
    }

    public int get_SlotId()
    {
        return Result();
    }

    public MysekaiConvertSlotState get_SlotState()
    {
        return Result();
    }

    public int get_TotalCompletedConvertCount()
    {
        return Result();
    }

    public int get_TotalConvertCount()
    {
        return Result();
    }

    private void set_ConsumedJewelQuantityForShorten(int value)
    {
        return;
    }

    private void set_ConvertItemModel(IMysekaiConvertItemModel value)
    {
        TailCall(Unresolved);
    }

    private void set_CurrentCompletedConvertCount(int value)
    {
        return;
    }

    private void set_NormalizedProgressTime(float value)
    {
        return;
    }

    private void set_ReceivedCount(int value)
    {
        return;
    }

    private void set_RemainingConvertCount(int value)
    {
        return;
    }

    private void set_RemainingTimeToCompleteConvert(TimeSpan value)
    {
        return;
    }

    private void set_SlotState(MysekaiConvertSlotState value)
    {
        return;
    }

    private void set_TotalCompletedConvertCount(int value)
    {
        return;
    }

    private void set_TotalConvertCount(int value)
    {
        return;
    }

}
