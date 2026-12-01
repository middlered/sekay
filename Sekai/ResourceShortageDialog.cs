// Sekai.ResourceShortageDialog
namespace Sekai;

class ResourceShortageDialog
{
    public ResourceShortageDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x8 == 0) goto B14;
        // cmp w9, w19
        if (ArmCondition.LS) goto B15;
        if (x21 == 0) goto B14;
        TailCall(Sekai.ResourceShortageDialogCell.Setup);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimationCallback()
    {
        DialogBase.OnFinishOpenAnimationCallback(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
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

    public void SetCollectionShortageText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        UnresolvedCall();
    }

    public void Setup(ResourceShortageDialogCell.CellData[] userMysekaiFixtureLayouts)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailCall(Sekai.Common1ButtonDialog.Open);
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

}
