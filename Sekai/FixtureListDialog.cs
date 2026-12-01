// Sekai.FixtureListDialog
namespace Sekai;

class FixtureListDialog
{
    public FixtureListDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // cmp w9, w20
        if (ArmCondition.LS) goto B9;
        if (x19 == 0) goto B8;
        // cmp w12, w11
        if (ArmCondition.LO) goto B8;
        // cmp x10, x9
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.FixtureListDialogCell.Setup);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    public override void OpenFromChain()
    {
        Common1ButtonDialog.Open(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
    }

    public void Setup(MasterMysekaiFixture[] resources)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        Common1ButtonDialog.Open(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
    }

    private void SetupListView()
    {
        // Generated implementations: 1, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
    }

    public static void ShowFixtureListDialog(MasterMysekaiFixture[] fixtures)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.FixtureListDialog.Setup);

    B8:
        UnresolvedCall();
    }

}
