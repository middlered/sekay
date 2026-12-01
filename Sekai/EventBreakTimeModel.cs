// Sekai.EventBreakTimeModel
namespace Sekai;

class EventBreakTimeModel
{
    public EventBreakTimeModel()
    {
        TailCall(System.Object..ctor);
    }

    private float CalculateBreakPointPercentage()
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B7;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B5;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B5:
        if (x8 == 0) goto B11;

    B7:
        // cmp w20, #1
        if (ArmCondition.LT) goto B9;

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private float CalculateBreakPointRatio()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B7;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B5;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B10;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B5:
        if (x8 == 0) goto B10;

    B7:
        // cmp w20, #1
        if (ArmCondition.LT) goto B9;
        // cmp w8, w20
        // cmp w8, #0

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private int CalculateDecreaseCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        EventBreakTimeUtility.CalculateRestTimeMillis(/* … */);
        // cmp x0, #1
        if (ArmCondition.LT) goto B11;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        return Result();

    B11:
        return Result();

    B14:
        UnresolvedCall();
    }

    private int CalculateDisplayCurrentPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        EventBreakTimeUtility.CalculateDisplayPointFromValues(/* … */);
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private long CalculateRestTimeMillis(long currentTimeMillis)
    {
        TailCall(Sekai.EventBreakTimeUtility.CalculateRestTimeMillis);
    }

    private float CalculateTimeUntilFullRecovery()
    {
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B5;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B22;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B5:
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B22;
        // cmp w20, #1
        // ccmp w21, #1, #8, ge
        if (ArmCondition.LT) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B19;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B11:
        if (x9 == 0) goto B21;

    B12:
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.GetCurrentTimestamp(/* … */);
        EventBreakTimeUtility.CalcTimeUntilNextDecrease(/* … */);
        if (x8 == 0) goto B22;

    B16:
        // fcmp s1, s2
        // fcmp s0, #0.0

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B20:
        UnresolvedCall();
        if (x9 != 0) goto B12;

    B21:
        if (x8 != 0) goto B16;

    B22:
        UnresolvedCall();
    }

    private float CalculateTimeUntilNextRecovery()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        TailCall(Sekai.EventBreakTimeUtility.CalcTimeUntilNextDecrease);

    B7:
        return Result();
    }

    public EventBreakTimeViewData CreateViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        EventBreakTimeModel.CalculateBreakPointRatio(/* … */);
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B9;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B17;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B7:
        if (x8 == 0) goto B17;

    B9:
        // cmp w20, #1
        if (ArmCondition.LT) goto B12;
        goto B12;

    B11:

    B12:
        EventBreakTimeModel.CalculateTimeUntilFullRecovery(/* … */);
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        // cmp w8, w9
        goto B18;

    B15:

    B18:
        UnresolvedCall();
        CallConstructor<EventBreakTimeViewData>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public bool DetectPointChange()
    {
        // cmn w8, #1
        if (ArmCondition.EQ) goto B5;
        if (x9 != 0) goto B13;

    B2:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B4;

    B3:

    B4:
        // cmp w9, w8
        return Result();

    B5:
        if (x9 == 0) goto B12;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B9;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B19;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B9:
        if (x9 == 0) goto B19;
        if (x9 != 0) goto B13;
        goto B2;

    B12:
        if (x9 == 0) goto B2;

    B13:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B19;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B16:
        if (x8 == 0) goto B19;
        // cmp w9, w8
        if (ArmCondition.NE) goto B3;
        goto B4;

    B19:
        UnresolvedCall();
    }

    public MasterEventBreakTime GetMasterBreakTime()
    {
        return Result();
    }

    public int GetServerCurrentPoint()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private int GetTotalCurrentPoint()
    {
        if (x8 == 0) goto B6;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B4;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B7;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B4:
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public UserEventBreakTime GetUserBreakTime()
    {
        return Result();
    }

    public bool HasReachedGaugeDisplayBorder()
    {
        if (x8 == 0) goto B3;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B4;
        // cmp w0, w8
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool HasReachedNotificationBorder()
    {
        if (x8 == 0) goto B3;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B4;
        // cmp w0, w8
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterEvent(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B16;
        MasterDataManager.GetMasterEventBreakTime(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B16;
        // cmp w0, w8
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public bool IsCurrentlyOverGaugeDisplayBorder()
    {
        return Result();
    }

    private bool IsNewerData(UserEventBreakTime newData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        if (x19 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x21, x8
        if (ArmCondition.LE) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B24;
        Mysekai.HarvestUserDataManager.GetUnreflectedBreakTimeIncrease(/* … */);
        if (x8 == 0) goto B25;

    B13:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B27;
        Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease(/* … */);

    B16:
        if (x8 == 0) goto B27;
        // cmp w10, w9
        if (ArmCondition.GE) goto B36;
        // cmp x9, x8
        return Result();

    B19:
        if (ArmCondition.NE) goto B35;

    B20:
        if (x9 == 0) goto B34;

    B34:
        // cmp w8, w9
        return Result();

    B35:
        return Result();

    B24:
        if (x8 != 0) goto B13;

    B25:
        // cmn w22, w21
        if (ArmCondition.MI) goto B27;

    B36:
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool IsOverMaxValue()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        // cmp w8, w9
        return Result();

    B3:
        return Result();
    }

    public bool ProcessDecrease()
    {
        EventBreakTimeModel.CalculateDecreaseCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B2;
        EventBreakTimeModel.UpdateBreakTimeData(/* … */);

    B2:
        // cmp w19, #0
        return Result();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x21 == 0) goto B11;
        EventBreakTimeModel.IsNewerData(/* … */);
        if (w0 == 0) goto B11;
        UnresolvedCall();
        if (x21 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateBreakTimeData(int decreaseCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        // cmp w19, #1
        if (ArmCondition.LT) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Math.Max(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public bool UpdateGaugeDisplayBorderState()
    {
        if (x8 == 0) goto B3;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B4;
        // cmp w0, w8

    B3:
        // cmp w9, w8
        return Result();

    B4:
        UnresolvedCall();
    }

}
