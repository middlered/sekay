// Sekai.Mysekai.RotateTest.StackData
namespace Sekai.Mysekai.RotateTest;

class StackData
{
    public StackData(FixtureBundleMeta meta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailCall(Sekai.Mysekai.RotateTest.StackData.Initialize);

    B4:
        UnresolvedCall();
    }

    private void Initialize()
    {
        // Generated implementations: 2, 232 bytes total.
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
        if (x19 == 0) goto B32;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B32;
        _ = CP.D2Array<__Il2CppFullySharedGenericType>.ColumnCount;
        if (x0 == 0) goto B32;
        _ = CP.D2Array<__Il2CppFullySharedGenericType>.RowCount;
        // cmp w8, #0
        // cmp w9, #0
        // cmp w19, #1
        // ccmp w0, #1, #8, ge
        if (ArmCondition.LT) goto B18;

    B11:

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B32;
        CP.D2Array<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B32;
        UnresolvedCall();
        // cmp w22, w24
        if (ArmCondition.NE) goto B12;
        // cmp w23, w19
        if (ArmCondition.NE) goto B11;

    B18:
        if (w8 == 0) goto B21;
        if (x22 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 != 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();
    }

    private void RotationToRight()
    {
        // Generated implementations: 2, 232 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B16;
        _ = System.Array.Length;
        if (x20 == 0) goto B16;

    B9:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x23 == 0) goto B16;
        if (x20 != 0) goto B9;

    B16:
        UnresolvedCall();

    B17:
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x21 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x21 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void SetRotation(Direction direction)
    {
        Mysekai.RotateTest.StackData.Initialize(/* … */);
        if (w19 == 0) goto B2;

    B1:
        Mysekai.RotateTest.StackData.RotationToRight(/* … */);
        if (ArmCondition.NE) goto B1;

    B2:
        return;
    }

    public Direction get_Direction()
    {
        return Result();
    }

    public List<StackEnableData> get_Tiles()
    {
        return Result();
    }

    private void set_Direction(Direction value)
    {
        return;
    }

    private void set_Tiles(List<StackEnableData> value)
    {
        TailCall(Unresolved);
    }

}
