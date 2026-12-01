// Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter
namespace Sekai.Mysekai.ActionButton;

class SelectFixtureHeadUpDisplayPresenter
{
    public SelectFixtureHeadUpDisplayPresenter(SelectFixtureHeadUpDisplayView viewSelectFixtureHeadUpDisplayView)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private void ChangeSelectCharacter(MysekaiUniqueID uid, MysekaiUniqueID prevUID, bool isSwitch, Action onClickHUD)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectNPC);

    B5:
        UnresolvedCall();
    }

    private void ChangeSelectFixture(MysekaiUniqueID uid, bool isSwitch, Action onClickHUD)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectFixture);

    B5:
        UnresolvedCall();
    }

    public void ChangeSelectFixture(PlayerActionButtonType actionButtonType, MysekaiUniqueID uid, MysekaiUniqueID prevUID, bool isSwitch, Action onClickHUD)
    {
        // cmp w1, #0x17
        if (ArmCondition.HI) goto B9;
        // tst w8, w9
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B11;
        Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectFixture(/* … */);

    B4:
        return;

    B5:
        if (w19 == 0) goto B4;
        // cmp w19, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B11;
        Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectNPC(/* … */);
        return;

    B9:
        if (x0 == 0) goto B11;
        Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void ChangeSelectSketchFixture(FixtureController target, bool isSwitch, Action onClickHUD)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ChangeSelectSketchFixture);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.Dispose);

    B5:
        UnresolvedCall();
    }

    public void ResetFollowTarget()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.ResetFollowTarget);

    B5:
        UnresolvedCall();
    }

    public void SetupSelectFixtureHeadUpDisplay()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.Setup);

    B5:
        UnresolvedCall();
    }

    public void Update()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.UpdateFollowTargetPos);

    B5:
        UnresolvedCall();
    }

    public PlayerActionButtonType get_PrevActionButtonType()
    {
        return Result();
    }

}
