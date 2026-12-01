// Sekai.Mysekai.HarvestUserDataManager
namespace Sekai.Mysekai;

class HarvestUserDataManager
{
    private HarvestUserDataManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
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

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.GatherService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void AddBreakTimeLocalIncreaseStack(int increaseAmount, int baseServerPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.LT) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        if (x21 == 0) goto B9;
        TailCall(Unresolved);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public bool CanCollectFixture(int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        goto B5;

    B21:

    B4:
        if (x0 == 0) goto B20;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B20;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B4;
        goto B14;

    B13:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B4;

    B14:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.LO) goto B20;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B21;

    B20:
        UnresolvedCall();

    B19:
        MysekaiUserDataUtility.GetFixtureTotalCount(/* … */);
        MysekaiUserDataUtility.GetFixtureMaxCount(/* … */);
        // cmp w8, w0
        return Result();
    }

    public bool CanCollectMaterial(int resourceId, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MysekaiUserDataUtility.IsMaterialReceivableOverPossessionLimit(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        goto B22;

    B4:
        if (x0 == 0) goto B23;
        goto B7;

    B24:

    B6:
        if (x0 == 0) goto B23;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B23;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        goto B16;

    B15:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;

    B16:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        // cmp w12, w11
        if (ArmCondition.LO) goto B23;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B24;

    B23:
        UnresolvedCall();

    B21:
        MysekaiUserDataUtility.GetTotalMaterialPossession(/* … */);
        MysekaiUserDataUtility.GetMaterialMaxCount(/* … */);
        // cmp w8, w0

    B22:
        return Result();
    }

    public bool CanCollectResource(MysekaiDropItemModel dropItemModel)
    {
        if (x1 == 0) goto B15;
        // cmp w8, #0x2c
        if (ArmCondition.HI) goto B13;
        // tst x9, x10
        if (ArmCondition.EQ) goto B4;
        return Result();

    B4:
        // cmp x8, #0x27
        if (ArmCondition.EQ) goto B14;
        // cmp x8, #0x29
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.Mysekai.HarvestUserDataManager.CanCollectMaterial);

    B13:
        return Result();

    B14:
        TailCall(Sekai.Mysekai.HarvestUserDataManager.CanCollectFixture);

    B15:
        UnresolvedCall();
    }

    public bool CanCollectResource(int resourceId, ResourceType resourceType, int quantity)
    {
        // cmp w2, #0x2c
        if (ArmCondition.HI) goto B8;
        // tst x9, x10
        if (ArmCondition.EQ) goto B3;
        return Result();

    B3:
        // cmp x8, #0x27
        if (ArmCondition.EQ) goto B6;
        // cmp x8, #0x29
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.Mysekai.HarvestUserDataManager.CanCollectMaterial);

    B8:
        return Result();

    B6:
        TailCall(Sekai.Mysekai.HarvestUserDataManager.CanCollectFixture);
    }

    public void Dispose()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public void EnqueueActionStack(IHarvestActionStack actionData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.HarvestUserDataManager.HarvestLogToString);

    B4:
        UnresolvedCall();
    }

    public UniTask ExecuteHarvestLogData()
    {
        // Async MoveNext: 5608 bytes, 369 blocks, 147 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Api.PostUserMysekaiGatherApi..ctor x1
        // Async call: Sekai.Api.PostUserMysekaiTutorialGatherApi..ctor x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.GatherService.Execute x2
        // Async call: Sekai.Mysekai.GatheringActionLogToAPIConverter.CreateGatherRequest x2
        // Async call: Sekai.Mysekai.GatheringActionLogToAPIConverter.CreateHarvestRequests x1
        // Async call: Sekai.Mysekai.HarvestService.Execute x2
        // Async call: Sekai.Mysekai.HarvestUserDataManager.RemoveGatherActionStack x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Action..ctor x2
        // Async call: System.ArgumentOutOfRangeException..ctor x1
        // Async call: System.Array.Clear x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Generated implementations: 4, 5684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool ExistsUnspawnTresureBox()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B9;

    B17:

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B15;

    B9:
        if (x9 == 0) goto B16;
        if (w10 != 0) goto B8;
        if (x0 == 0) goto B16;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B17;
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public void FinishSpawnTreasureBox(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (ArmCondition.LE) goto B8;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B7:
        return;

    B8:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public static HarvestUserDataManager GetIfCreated()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static int GetLocalBreakPointSafe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.HarvestUserDataManager.GetLocalBreakTimePointIncrease);

    B4:
        return Result();
    }

    public int GetLocalBreakTimePointIncrease()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);
    }

    public int GetMaterialCount(int resoruceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        goto B5;

    B4:
        if (x0 == 0) goto B21;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B21;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B4;
        goto B14;

    B13:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B4;

    B14:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.LO) goto B21;
        // cmp x10, x9
        if (ArmCondition.NE) goto B21;
        // cmp w9, w19
        if (ArmCondition.NE) goto B4;
        goto B4;

    B20:
        MysekaiUserDataUtility.GetMaterialCount(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    public int GetServerBreakTimePoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public int GetToolDurability(int toolId, int userDataToolDurability)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        goto B5;

    B4:
        if (x0 == 0) goto B21;

    B5:
        // cmp w22, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B21;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B4;
        goto B14;

    B13:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B4;

    B14:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        // cmp w12, w11
        if (ArmCondition.LO) goto B21;
        // cmp x10, x9
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B4;
        // cmp w8, w20
        goto B4;

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    public StaminaData GetUnSynchronizedStaminaData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B53;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B5;

    B53:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B10:

    B11:
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B38;
        if (x20 != 0) goto B11;

    B27:
        UnresolvedCall();
        goto B40;

    B28:
        if (x21 == 0) goto B36;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B54:
        CallIndirect(x9);
        if (x0 != 0) goto B10;

    B42:
        goto B27;

    B34:

    B35:
        CallIndirect(x8);

    B36:
        if (x20 != 0) goto B43;
        return Result();

    B38:
        UnresolvedCall();
        goto B40;

    B39:
        UnresolvedCall();

    B40:

    B41:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B29;
        goto B36;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetUnreflectedBreakTimeIncrease(long serverLastIncreaseAt)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public IEnumerable<UserMysekaiTreasureBox> GetUnspawnTresureBoxes()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private void HarvestLogToString(IHarvestActionStack logData, bool isError = false)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x21 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B19;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B35;

    B7:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        if (x20 == 0) goto B82;
        System.Text.StringBuilder.Append(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B82;
        UnresolvedCall();
        if (x21 == 0) goto B82;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B24:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        if (x22 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B27:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B30:
        // cmp w8, #2
        if (ArmCondition.LS) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B33:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        goto B56;

    B35:
        if (x20 == 0) goto B82;
        System.Text.StringBuilder.Append(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B82;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B39:
        if (w8 == 0) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B42:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B45:
        // cmp w8, #2
        if (ArmCondition.LS) goto B80;
        UnresolvedCall();
        if (x23 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B48:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B51:
        // cmp w8, #4
        if (ArmCondition.LS) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B54;
        UnresolvedCall();
        if (x0 == 0) goto B81;

    B54:
        // cmp w8, #5
        if (ArmCondition.LS) goto B80;
        UnresolvedCall();

    B56:
        System.String.Format(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (w19 == 0) goto B63;
        if (x8 == 0) goto B70;
        if ((w8 & (1UL << 0)) == 0) goto B71;

    B59:
        if (w8 == 0) goto B72;

    B60:
        if ((w8 & (1UL << 0)) == 0) goto B73;

    B61:
        if (w8 == 0) goto B85;

    B83:
        CP.LogUtility.LogError(/* … */);
        goto B69;

    B63:
        if (x8 == 0) goto B75;
        if ((w8 & (1UL << 0)) == 0) goto B76;

    B65:
        if (w8 == 0) goto B77;

    B66:
        if ((w8 & (1UL << 0)) == 0) goto B78;

    B67:
        if (w8 == 0) goto B86;

    B84:
        CP.LogUtility.WriteLog(/* … */);

    B69:
        return;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B71:
        UnresolvedCall();
        if (w8 != 0) goto B60;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B73:
        UnresolvedCall();
        if (w8 != 0) goto B83;

    B85:
        UnresolvedCall();
        goto B83;

    B75:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B76:
        UnresolvedCall();
        if (w8 != 0) goto B66;

    B77:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B67;

    B78:
        UnresolvedCall();
        if (w8 != 0) goto B84;

    B86:
        UnresolvedCall();
        goto B84;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();

    B82:
        UnresolvedCall();
    }

    public bool IsNewGetMaterial(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        MysekaiUserDataUtility.IsNewMaterial(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool IsSpawningTreasureBox(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public void MarkEarnedMaterial(int resourceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void RemoveActionStack(IHarvestActionStack actionStack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    private void RemoveGatherActionStack(List<GatherStackData> actionStacks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RemoveHarvestActionStack(List<HarvestStackData> actionStacks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveReflectedBreakTimeStacks(int currentServerPoint, long apiStartTimestamp)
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
        if (x22 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B5;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll);

    B5:
        UnresolvedCall();
    }

    public void ResetHarvestInBreakTimeFlag()
    {
        return;
    }

    public void ResetLocalBreakTimePointIncrease()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask ScheduleExecuteHarvestLogData()
    {
        // Async MoveNext: 1776 bytes, 116 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ClientConfig.Mysekai.get_HarvestAPIInterval x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1788 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetHarvestInBreakTime(bool isInBreakTime)
    {
        return;
    }

    public void StartProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void StartSpawnTreasureBox(int siteId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void StartTresureBox(UserMysekaiTreasureBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask<bool> SyncTresureBoxSpawned(int siteId, int seq, MysekaiSiteHarvestRefreshType mysekaiSiteHarvestRefreshType, float x, float z)
    {
        // Async MoveNext: 2004 bytes, 114 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Api.PatchUserMysekaiSpawnApi..ctor x1
        // Async call: Sekai.ApiData.UserMysekaiHarvestSpawnRequest..ctor x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.SyncTresureBoxSpawned x1
        // Async call: Sekai.Mysekai.MysekaiTreasureBoxSpawnService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiTreasureBoxSpawnService.Execute x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x2
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove x2
        // Async call: System.Enum.ToString x1
        // Async call: System.String.ToLower x1
        // Generated implementations: 2, 2096 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask WaitHarvestSync()
    {
        // Async MoveNext: 932 bytes, 52 blocks, 21 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool WasHarvestInBreakTime()
    {
        return Result();
    }

    private List<IHarvestActionStack> get_ActionStacks()
    {
        return Result();
    }

    private GatherService get_GatherService()
    {
        return Result();
    }

    private HarvestService get_HarvestService()
    {
        return Result();
    }

    public bool get_HasVisitedHarvestSiteInCurrentSession()
    {
        return Result();
    }

    public static HarvestUserDataManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x19 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x19 != 0) goto B2;

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestUserDataManager>(/* … */);
        return Result();
    }

    public static bool get_IsCreated()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp x8, #0
        return Result();
    }

    public Action get_OnDataMismatchError()
    {
        return Result();
    }

    private void set_ActionStacks(List<IHarvestActionStack> value)
    {
        TailCall(Unresolved);
    }

    private void set_GatherService(GatherService value)
    {
        TailCall(Unresolved);
    }

    private void set_HarvestService(HarvestService value)
    {
        TailCall(Unresolved);
    }

    public void set_HasVisitedHarvestSiteInCurrentSession(bool value)
    {
        return;
    }

    private static void set_Instance(HarvestUserDataManager value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public void set_OnDataMismatchError(Action value)
    {
        TailCall(Unresolved);
    }

}
