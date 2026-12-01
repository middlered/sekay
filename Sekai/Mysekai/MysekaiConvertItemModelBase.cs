// Sekai.Mysekai.MysekaiConvertItemModelBase
namespace Sekai.Mysekai;

class MysekaiConvertItemModelBase
{
    protected MysekaiConvertItemModelBase(MasterMysekaiConvertItem masterMysekaiConvertItem)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        _ = ApiData.MasterMysekaiConvertItem.HasConvertLimit;
        Mysekai.MysekaiConvertItemModelBase.SetupConvertibleCount(/* … */);
        Mysekai.MysekaiConvertUtility.GetCurrentConvertFixtureLevel(/* … */);
        // cmp w20, w0
        // cmp x8, #0
        if (ArmCondition.LE) goto B3;
        return Result();

    B3:
        // cmp x8, #0
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public int CompareTo(IMysekaiConvertItemModel other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0
        if (ArmCondition.LE) goto B10;

    B3:
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B18;
        goto B67;

    B10:
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B16:
        return Result();

    B17:
        CallIndirect(x8);
        if (w0 != 0) goto B67;

    B18:
        return Result();

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B20:
        // cmp w8, #1
        if (ArmCondition.GE) goto B3;

    B67:
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B22:
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B37;
        goto B40;

    B29:
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B68;

    B35:
        return Result();

    B36:
        CallIndirect(x8);
        if (w0 != 0) goto B40;

    B37:
        return Result();

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B68:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B40:
        _ = Mysekai.MysekaiConvertItemModelBase.EnoughConsumedResources;
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B49;

    B47:
        return Result();

    B48:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B47;

    B49:
        _ = Mysekai.MysekaiConvertItemModelBase.EnoughConsumedResources;
        if (w0 == 0) goto B56;
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B65;

    B56:
        if (x19 == 0) goto B66;
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        System.Int32.CompareTo(/* … */);
        return Result();

    B64:
        CallIndirect(x8);
        if (w0 != 0) goto B56;

    B65:
        return Result();

    B66:
        UnresolvedCall();
    }

    public bool Equals(IMysekaiConvertItemModel other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.NE) goto B14;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B16;

    B13:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.EQ) goto B8;

    B14:
        return Result();

    B15:

    B16:
        CallIndirect(x8);
        // cmp w20, w0
        return Result();
    }

    private int EvaluateConvertibleCountWithUserResources(int convertibleCount)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterResourceBox(/* … */);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w19, #2
        if (ArmCondition.LT) goto B20;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B10;

    B22:
        // cmp w24, w19
        if (ArmCondition.EQ) goto B20;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B12:
        // cmp w22, w8
        if (ArmCondition.HS) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        // cmp w26, w8
        if (ArmCondition.LT) goto B19;
        // cmp w22, w8
        if (ArmCondition.LT) goto B12;
        goto B22;

    B17:
        // cmp w8, #0
        if (ArmCondition.LE) goto B20;

    B18:
        UnresolvedCall();

    B19:

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private IEnumerable<MysekaiConvertConsumedResourceModel> GetConsumedResourceList(int convertCount)
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterResourceBox(/* … */);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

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
        TailCall(System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    private int GetConvertMinutes(int convertCount)
    {
        Mysekai.MysekaiConvertItemModelBase.GetOnceConvertMinutes(/* … */);
        return Result();
    }

    public DateTime GetEndAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B5:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.TimestampToDateTime);

    B6:
        UnresolvedCall();
    }

    public int GetOnceConvertMinutes()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x8 == 0) goto B11;
        Mysekai.MysekaiConvertUtility.GetConvertTimeDecreaseRate(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (x8 == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    public DateTime GetResetAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        if (w8 == 0) goto B9;
        TailCall(Sekai.TimeUtility.GetNextMonthFirst);

    B7:
        if (w8 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiUtility.GetWeeklyRefreshDateTime);

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.GetWeeklyRefreshDateTime);

    B9:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.GetNextMonthFirst);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsDisplayable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp x19, #1
        if (ArmCondition.LT) goto B8;
        // cmp x20, #1
        if (ArmCondition.LT) goto B9;
        if (w8 == 0) goto B11;
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B7:
        return Result();

    B8:
        return Result();

    B9:
        if (w8 == 0) goto B12;
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);

    B11:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B12:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsPassedCurrentTime);
    }

    public bool IsMatch(int tabId)
    {
        if (x8 == 0) goto B5;
        // cmp w8, w1
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsRefreshed(UserMysekaiConvertItemHistory convertItemHistory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiUtility.HasCrossedWeeklyRefresh);

    B8:
        return Result();

    B9:
        if (w8 == 0) goto B12;
        TailCall(Sekai.Mysekai.MysekaiUtility.HasCrossedMonthlyRefresh);

    B11:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HasCrossedWeeklyRefresh);

    B12:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HasCrossedMonthlyRefresh);

    B13:
        UnresolvedCall();
    }

    public virtual void Setup(int convertCount)
    {
        Mysekai.MysekaiConvertItemModelBase.GetOnceConvertMinutes(/* … */);
        Mysekai.MysekaiConvertItemModelBase.GetConsumedResourceList(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        _ = Mysekai.MysekaiConvertItemModelBase.EnoughConsumedResources;
        return;

    B3:
        return;
    }

    private void SetupConvertibleCount()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.MysekaiConvertItemModelBase.IsRefreshed(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x20 == 0) goto B15;
        if (x8 != 0) goto B17;
        goto B15;

    B9:
        Mysekai.MysekaiConvertItemModelBase.EvaluateConvertibleCountWithUserResources(/* … */);
        if (w8 != 0) goto B21;

    B23:
        UnresolvedCall();

    B21:
        System.Math.Min(/* … */);
        // cmp w0, #1
        return;

    B11:
        Mysekai.MysekaiConvertItemModelBase.IsRefreshed(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B15;

    B13:
        if (x20 == 0) goto B16;
        if (x8 != 0) goto B17;

    B15:
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B15;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        Mysekai.MysekaiConvertItemModelBase.EvaluateConvertibleCountWithUserResources(/* … */);
        if (w8 != 0) goto B21;
        goto B23;
    }

    public void SetupObtainUserResources(UserResource[] userResources)
    {
        TailCall(Unresolved);
    }

    private void SetupReleased()
    {
        Mysekai.MysekaiConvertUtility.GetCurrentConvertFixtureLevel(/* … */);
        // cmp w20, w0
        return;
    }

    public int get_ChoiceId()
    {
        return Result();
    }

    public IEnumerable<MysekaiConvertConsumedResourceModel> get_ConsumedUserResourceModelList()
    {
        return Result();
    }

    public int get_ConvertCount()
    {
        return Result();
    }

    public float get_ConvertMinutes()
    {
        return Result();
    }

    public int get_ConvertibleCount()
    {
        return Result();
    }

    public long get_EndAt()
    {
        return Result();
    }

    public bool get_EnoughConsumedResources()
    {
        // Generated implementations: 1, 24 bytes total.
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
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);
    }

    public bool get_HasConvertLimit()
    {
        return Result();
    }

    public bool get_HasConvertibleCount()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_HasMultipleObtainResources()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #1
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_Id()
    {
        return Result();
    }

    public bool get_IsAllowedToConvertStart()
    {
        return Result();
    }

    public bool get_IsLimited()
    {
        return Result();
    }

    public bool get_IsReleased()
    {
        return Result();
    }

    public bool get_IsResetItem()
    {
        return Result();
    }

    public string get_ObtainedItemDescription()
    {
        return Result();
    }

    public string get_ObtainedItemName()
    {
        return Result();
    }

    public int get_ObtainedItemQuantity()
    {
        return Result();
    }

    public int get_OnceConvertLimit()
    {
        return Result();
    }

    public int get_OnceConvertibleCount()
    {
        return Result();
    }

    public int get_RequiredConvertFixtureLevel()
    {
        return Result();
    }

    public UserResource get_SingleObtainResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public long get_StartAt()
    {
        return Result();
    }

    protected void set_ChoiceId(int value)
    {
        return;
    }

    private void set_ConsumedUserResourceModelList(IEnumerable<MysekaiConvertConsumedResourceModel> value)
    {
        TailCall(Unresolved);
    }

    private void set_ConvertCount(int value)
    {
        return;
    }

    private void set_ConvertMinutes(float value)
    {
        return;
    }

    private void set_ConvertibleCount(int value)
    {
        return;
    }

    protected void set_IsAllowedToConvertStart(bool value)
    {
        return;
    }

    private void set_IsReleased(bool value)
    {
        return;
    }

    protected void set_ObtainedItemDescription(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_ObtainedItemName(string value)
    {
        TailCall(Unresolved);
    }

    protected void set_ObtainedItemQuantity(int value)
    {
        return;
    }

    private void set_OnceConvertibleCount(int value)
    {
        return;
    }

}
