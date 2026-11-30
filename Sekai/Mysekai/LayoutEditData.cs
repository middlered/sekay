// Sekai.Mysekai.LayoutEditData
namespace Sekai.Mysekai;

class LayoutEditData
{
    public LayoutEditData(GridPosition startPosition, Direction dir, FixtureController fixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public List<LayoutEditData> GetStackedFixtures()
    {
        return Result();
    }

    public void SetCanReset(bool canReset)
    {
        return;
    }

    public void SetPrePlacement(bool isPrePlacement)
    {
        return;
    }

    public void SetStackedFixtures(List<FixtureController> fixtures)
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
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B20;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        _ = Mysekai.FixtureController.FixtureDirection;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditData>(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        goto B9;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateStartPosition()
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public bool get_CanReset()
    {
        return Result();
    }

    public FixtureController get_Fixture()
    {
        return Result();
    }

    public bool get_IsPrePlacement()
    {
        return Result();
    }

    public Direction get_StartDirection()
    {
        return Result();
    }

    public GridPosition get_StartPosition()
    {
        return Result();
    }

    private void set_CanReset(bool value)
    {
        return;
    }

    private void set_Fixture(FixtureController value)
    {
        TailCall(Unresolved);
    }

    private void set_IsPrePlacement(bool value)
    {
        return;
    }

    private void set_StartDirection(Direction value)
    {
        return;
    }

    private void set_StartPosition(GridPosition value)
    {
        return;
    }

}
