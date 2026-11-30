// Sekai.Mysekai.TileNeighbourData
namespace Sekai.Mysekai;

class TileNeighbourData
{
    public TileNeighbourData(GridPosition position, int fixtureId, GridData grid)
    {
        UnresolvedCall();
        return Result();
    }

    private bool CanConnect(GridPosition target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B6;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B38;

    B6:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B7:
        if (w8 == 0) goto B10;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 != 0) goto B11;
        goto B38;

    B10:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B38;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x21 == 0) goto B27;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B15;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B39;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B40;

    B38:

    B39:
        return Result();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_CanConnectD()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectLD()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectLU()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectR()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectRD()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectRU()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

    public bool get_CanConnectU()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.TileNeighbourData.CanConnect(/* … */);
        return Result();
    }

}
