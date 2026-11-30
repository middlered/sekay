// Sekai.Mysekai.LayoutPlanningData
namespace Sekai.Mysekai;

class LayoutPlanningData
{
    public LayoutPlanningData(GridPosition startPosition, FixtureController fixture)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateMoveToPosition()
    {
        if (x0 == 0) goto B2;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public FixtureController get_Fixture()
    {
        return Result();
    }

    public GridPosition get_MoveToPosition()
    {
        return Result();
    }

    public GridPosition get_StartPosition()
    {
        return Result();
    }

    private void set_Fixture(FixtureController value)
    {
        TailCall(Unresolved);
    }

    private void set_MoveToPosition(GridPosition value)
    {
        return;
    }

    private void set_StartPosition(GridPosition value)
    {
        return;
    }

}
