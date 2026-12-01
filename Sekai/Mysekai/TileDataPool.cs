// Sekai.Mysekai.TileDataPool
namespace Sekai.Mysekai;

class TileDataPool
{
    public TileDataPool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.Mysekai.TileDataPool.Clear);
    }

    public void Add(int key, MysekaiUniqueID uId, int fixturId, FixtureLayoutData layoutData)
    {
        if ((w1 & (1UL << 31)) != 0) goto B16;
        if (x8 == 0) goto B18;
        // cmp w9, w1
        if (ArmCondition.LS) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B5:
        if (x25 == 0) goto B18;
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B8:
        // cmp w8, w21
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        if (x23 == 0) goto B18;
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B12:
        // cmp w8, w21
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w9, w21
        if (ArmCondition.LS) goto B19;
        // cmp w9, w10
        if (ArmCondition.GE) goto B17;

    B16:
        return;

    B17:
        TailCall(Sekai.Mysekai.TileDataPool.Resize);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AddJointData(int key, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w21 & (1UL << 31)) != 0) goto B17;
        if (x8 == 0) goto B19;
        // cmp w9, w21
        if (ArmCondition.LS) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B23:
        if (x25 == 0) goto B19;
        // cmp w8, w21
        if (ArmCondition.LS) goto B20;
        if (x8 != 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B12:
        // cmp w8, w21
        if (ArmCondition.LS) goto B20;
        UnresolvedCall();
        if (x25 == 0) goto B19;

    B14:
        // cmp w8, w21
        if (ArmCondition.LS) goto B20;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        // cmp w9, w10
        if (ArmCondition.GE) goto B18;

    B17:
        return;

    B18:
        TailCall(Sekai.Mysekai.TileDataPool.Resize);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Clear()
    {
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B2:
        if (x8 == 0) goto B14;
        // cmp x20, x9
        if (ArmCondition.HS) goto B15;
        if (x8 == 0) goto B14;
        // cmp x20, x9
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp x20, x9
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp x20, x9
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp x20, x9
        if (ArmCondition.HS) goto B15;
        // cmp x20, x8
        if (ArmCondition.LT) goto B2;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public static void CreateInstance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B2:
        if (x8 == 0) goto B12;

    B3:
        TailCall(Sekai.Mysekai.TileDataPool.Clear);

    B10:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;

    B11:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.TileDataPool>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Unresolved);
    }

    public void Delete(int key)
    {
        if ((w1 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B14;
        // cmp w9, w1
        if (ArmCondition.LS) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        TailCall(Unresolved);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void Dispose()
    {
        Mysekai.TileDataPool.Clear(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public bool IsJointValueExist(int key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        // cmp w9, w19
        if (ArmCondition.LS) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public bool IsKeyExist(int key)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public bool IsValueExist(int key)
    {
        if (x8 == 0) goto B3;
        // cmp w9, w1
        if (ArmCondition.LS) goto B4;
        // cmn w8, #1
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public void RemoveJointData(int key, MysekaiUniqueID uId)
    {
        // Generated implementations: 1, 112 bytes total.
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
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        if (w9 == 0) goto B38;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 != 0) goto B18;
        goto B25;

    B38:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B18:
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;

    B25:
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        if (x8 == 0) goto B33;
        // cmp w8, #0
        if (ArmCondition.LE) goto B41;

    B29:
        return;

    B41:
        if (x8 == 0) goto B33;
        // cmp w9, w19
        if (ArmCondition.LS) goto B34;
        TailCall(Unresolved);

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private void Resize(int newSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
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
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B35;
        if (x9 == 0) goto B52;
        if (x8 == 0) goto B85;
        if (x8 == 0) goto B91;
        goto B66;

    B65:
        // cmp x25, x19
        if (ArmCondition.EQ) goto B35;

    B66:
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        if (x26 == 0) goto B52;
        if (x27 == 0) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B70:
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        if (x26 == 0) goto B52;
        if (x27 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B75:
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B52;
        // cmp x19, x9
        if (ArmCondition.HS) goto B50;
        if (x28 == 0) goto B52;
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        if (x26 == 0) goto B52;
        if (x27 == 0) goto B81;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B81:
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        if (x20 == 0) goto B52;
        // cmp x19, x8
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B52;
        // cmp x19, x9
        if (ArmCondition.HS) goto B50;
        if (w9 == 0) goto B65;
        goto B65;

    B35:
        // cmp w9, w8
        if (ArmCondition.GE) goto B48;

    B37:
        if (x8 == 0) goto B52;
        // cmp w28, w9
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B52;
        // cmp w28, w9
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B52;
        // cmp w28, w9
        if (ArmCondition.HS) goto B50;
        if (x8 == 0) goto B52;
        // cmp w28, w9
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B52;
        // cmp w28, w9
        if (ArmCondition.HS) goto B50;
        // cmp x23, x20
        if (ArmCondition.NE) goto B37;

    B48:
        return;

    B85:
        if (w8 == 0) goto B50;
        if (x19 == 0) goto B52;
        if (x20 == 0) goto B89;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B89:
        if (w8 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();

    B91:
        if (w8 != 0) goto B92;

    B50:
        UnresolvedCall();

    B92:
        if (x22 != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        if (x20 == 0) goto B56;
        UnresolvedCall();
        if (x0 != 0) goto B56;

    B55:
        UnresolvedCall();
        UnresolvedCall();

    B56:
        if (w8 == 0) goto B50;
        UnresolvedCall();
        if (w8 == 0) goto B50;
        if (x21 == 0) goto B52;
        if (x20 == 0) goto B97;
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B97:
        if (w8 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetJointData(int key, MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B16;
        if (x8 == 0) goto B17;
        // cmp w9, w20
        if (ArmCondition.LS) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x25 == 0) goto B17;
        // cmp w8, w20
        if (ArmCondition.LS) goto B18;
        if (x8 != 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        // cmp w8, w20
        if (ArmCondition.LS) goto B18;
        UnresolvedCall();
        if (x25 == 0) goto B17;

    B13:
        // cmp w8, w20
        if (ArmCondition.LS) goto B18;
        if (x0 == 0) goto B17;
        TailCall(Unresolved);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyNotFoundException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetValue(int key, MysekaiUniqueID uId, int fixtureID, FixtureLayoutData layoutData)
    {
        if ((w1 & (1UL << 31)) != 0) goto B15;
        if (x8 == 0) goto B16;
        // cmp w9, w1
        if (ArmCondition.LS) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x25 == 0) goto B16;
        if (x4 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B7:
        // cmp w8, w20
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        if (x23 == 0) goto B16;
        if (x22 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B11:
        // cmp w8, w20
        if (ArmCondition.LS) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        // cmp w9, w20
        if (ArmCondition.LS) goto B17;

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.KeyNotFoundException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_AllocationCounter()
    {
        return Result();
    }

    public int get_ArraySize()
    {
        return Result();
    }

    public int get_Capacity()
    {
        return Result();
    }

    public static bool get_ExistInstance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp x8, #0
        return Result();
    }

    public int[] get_FixtureIdList()
    {
        return Result();
    }

    public static TileDataPool get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public bool[] get_IsKeyExistList()
    {
        return Result();
    }

    public List<MysekaiUniqueID>[] get_JointFixtureUIDList()
    {
        return Result();
    }

    public int get_LastKey()
    {
        return Result();
    }

    public FixtureLayoutData[] get_LayoutDataList()
    {
        return Result();
    }

    public int get_TileDataCount()
    {
        return Result();
    }

    public MysekaiUniqueID[] get_UIdList()
    {
        return Result();
    }

    public void set_AllocationCounter(int value)
    {
        return;
    }

    private void set_FixtureIdList(int[] value)
    {
        TailCall(Unresolved);
    }

    private static void set_Instance(TileDataPool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private void set_IsKeyExistList(bool[] value)
    {
        TailCall(Unresolved);
    }

    private void set_JointFixtureUIDList(List<MysekaiUniqueID>[] value)
    {
        TailCall(Unresolved);
    }

    public void set_LastKey(int value)
    {
        return;
    }

    private void set_LayoutDataList(FixtureLayoutData[] value)
    {
        TailCall(Unresolved);
    }

    private void set_TileDataCount(int value)
    {
        return;
    }

    private void set_UIdList(MysekaiUniqueID[] value)
    {
        TailCall(Unresolved);
    }

}
