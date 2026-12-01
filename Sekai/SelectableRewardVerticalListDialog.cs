// Sekai.SelectableRewardVerticalListDialog
namespace Sekai;

class SelectableRewardVerticalListDialog
{
    public SelectableRewardVerticalListDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        UIPartsThumbnailRewardListCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public override void OpenFromChain()
    {
        Common2ButtonDialog.Open(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
    }

    public void Setup(List<UserResource> resources, DialogBase.OpenSE se, string titleKey = "WORD_RECEIVE_PRESENT")
    {
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        Common2ButtonDialog.Open(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B6:
        UnresolvedCall();
    }

    private void SetupListView()
    {
        // Generated implementations: 1, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);
    }

}
