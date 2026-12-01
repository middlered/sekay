// Sekai.Mysekai.TileData
namespace Sekai.Mysekai;

class TileData
{
    static TileData()
    {
        return Result();
    }

    public void Allocate()
    {
        return;
    }

    public void Clear()
    {
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        Mysekai.TileDataPool.Delete(/* … */);

    B10:
        return;

    B6:
        UnresolvedCall();
    }

    private static bool FindEmptyKey(int startKey, out int resultKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B29;
        _ = Mysekai.TileDataPool.Capacity;
        // cmp w24, w0
        if (ArmCondition.GE) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B29;
        // cmp w23, w9
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B35:
        Mysekai.TileDataPool.IsKeyExist(/* … */);
        if (w0 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B29;
        _ = Mysekai.TileDataPool.Capacity;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B17:
        if (w8 == 0) goto B27;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        goto B24;

    B23:

    B24:
        // cmp w24, w19
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B29:
        UnresolvedCall();
    }

    public void RemoveJointData(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B14;
        Mysekai.TileDataPool.RemoveJointData(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void Set(MysekaiUniqueID uId, int fixtureID, FixtureLayoutData layoutData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B18;
        Mysekai.TileDataPool.SetValue(/* … */);
        goto B17;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B16;
        Mysekai.TileData.FindEmptyKey(/* … */);
        if (w0 == 0) goto B17;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B19;
        TailCall(Sekai.Mysekai.TileDataPool.Add);

    B16:
        UnresolvedCall();
        Mysekai.TileData.FindEmptyKey(/* … */);
        if (w0 != 0) goto B30;

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B26;

    B19:
        UnresolvedCall();
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        TailCall(CP.LogUtility.LogException);

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetJointData(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w9 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B18;
        Mysekai.TileDataPool.SetJointData(/* … */);
        goto B17;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B19;
        if (w8 == 0) goto B16;
        Mysekai.TileData.FindEmptyKey(/* … */);
        if (w0 == 0) goto B17;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B19;
        TailCall(Sekai.Mysekai.TileDataPool.AddJointData);

    B16:
        UnresolvedCall();
        Mysekai.TileData.FindEmptyKey(/* … */);
        if (w0 != 0) goto B30;

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B26;

    B19:
        UnresolvedCall();
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        TailCall(CP.LogUtility.LogException);

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public GridPosition get_Center()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 != 0) goto B18;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B13;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w9, w10
        if (ArmCondition.HS) goto B17;
        if (x8 == 0) goto B13;
        return Result();

    B13:
        if (w8 == 0) goto B15;
        return Result();

    B15:
        UnresolvedCall();
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public int get_FixtureId()
    {
        if (w8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        return Result();

    B6:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public bool get_IsExists()
    {
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B10;
        Mysekai.TileDataPool.IsKeyExist(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.TileDataPool.IsValueExist);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_IsJointExists()
    {
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B10;
        Mysekai.TileDataPool.IsKeyExist(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.TileDataPool.IsJointValueExist);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_IsNotNull()
    {
        return Result();
    }

    public bool get_IsNull()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsNullOrEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = Mysekai.TileData.IsExists;
        return Result();

    B6:
        return Result();
    }

    public bool get_IsNullOrJointEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = Mysekai.TileData.IsJointExists;
        return Result();

    B6:
        return Result();
    }

    public List<MysekaiUniqueID> get_JointFixtureUIDs()
    {
        if (w8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        return Result();

    B6:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public FixtureLayoutData get_LayoutData()
    {
        if (w8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        return Result();

    B6:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public MysekaiUniqueID get_UId()
    {
        if (w8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        return Result();

    B6:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

}
