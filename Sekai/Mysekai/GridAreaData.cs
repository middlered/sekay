// Sekai.Mysekai.GridAreaData
namespace Sekai.Mysekai;

class GridAreaData
{
    public GridAreaData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public GridAreaData(GridAreaData source)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B18;
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool GetInnerState(FixtureLayoutData layoutData, GridData targetGridData)
    {
        // Generated implementations: 4, 464 bytes total.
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
        if (x22 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        if (w8 == 0) goto B8;
        if (x23 != 0) goto B12;
        goto B9;

    B7:
        goto B45;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x24 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x24 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x25 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x25 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Min<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B29;
        if (x25 != 0) goto B33;
        goto B30;

    B29:
        UnresolvedCall();
        if (x25 != 0) goto B33;

    B30:
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x20 == 0) goto B50;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.GridPosition.op_Addition(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x19 == 0) goto B50;
        // cmp w9, w8, sxtb
        if (ArmCondition.GT) goto B44;
        if (w8 == 0) goto B41;
        // cmp w24, w8, sxtb
        if (ArmCondition.LT) goto B44;
        goto B42;

    B41:
        UnresolvedCall();
        // cmp w24, w8, sxtb
        if (ArmCondition.LT) goto B44;

    B42:
        if (w8 == 0) goto B46;
        // cmp w23, w21, asr #24
        if (ArmCondition.LE) goto B47;

    B44:

    B45:
        return Result();

    B46:
        UnresolvedCall();
        // cmp w23, w21, asr #24
        if (ArmCondition.GT) goto B44;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        // cmp w19, w20, asr #24
        goto B45;

    B50:
        UnresolvedCall();
    }

    public bool GetOverlapState(FixtureController fixtureController, List<FixtureController> otherFixtureList)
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
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B45;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.FixtureController.Center;
        if (x24 == 0) goto B48;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x19 == 0) goto B49;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B33;
        _ = Mysekai.FixtureController.BoundingBox;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.GridBound.IntersectsXZ(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        Mysekai.FixtureController.IsInAddUsingGridXZ(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B27:
        goto B29;

    B28:

    B29:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B50;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        goto B43;

    B33:
        UnresolvedCall();
        goto B57;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        goto B30;

    B42:

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B47;

    B44:
        // cmp w24, #7
        return Result();

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B52;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B44;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B57;

    B49:
        UnresolvedCall();
        goto B57;

    B50:
        UnresolvedCall();
        goto B57;

    B51:
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();
        goto B70;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B69;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B69:

    B70:
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B44;
        goto B47;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetSquareMin(Vector3Int size)
    {
        // cmp w8, #0
        // cmp w11, #0
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    public void Rotate(Direction direction, bool isCenterZero = true)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if ((w24 & (1UL << 0)) == 0) goto B18;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B36;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        goto B6;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B37;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        goto B18;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        Mysekai.SiteLayoutUtility.CalculateRotatedPosition(/* … */);
        Mysekai.SiteLayoutUtility.AdjustRotatePosition(/* … */);
        if (w8 == 0) goto B34;
        if (w8 == 0) goto B35;

    B33:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        System.Math.Max(/* … */);
        return;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B35:
        UnresolvedCall();
        goto B33;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B29;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetOverlapState(bool isOverlap)
    {
        return;
    }

    public void Setup(D2Array<bool> metaData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        _ = CP.D2Array<__Il2CppFullySharedGenericType>.RowCount;
        _ = CP.D2Array<__Il2CppFullySharedGenericType>.ColumnCount;
        // cmp w23, #0
        // cmp w24, #0
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.GridPosition.op_Addition(/* … */);
        // cmp w26, #1
        // ccmp w22, #1, #8, ge
        if (ArmCondition.GE) goto B7;

    B6:
        return;

    B7:
        goto B9;

    B8:
        // cmp w23, w26
        if (ArmCondition.EQ) goto B6;

    B9:
        goto B11;

    B10:
        // cmp w22, w26
        if (ArmCondition.EQ) goto B8;

    B11:
        CP.D2Array<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B10;
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B17;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        goto B10;

    B17:
        UnresolvedCall();
    }

    public bool get_HasEnableTile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsOverlap()
    {
        return Result();
    }

}
