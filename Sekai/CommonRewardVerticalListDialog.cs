// Sekai.CommonRewardVerticalListDialog
namespace Sekai;

class CommonRewardVerticalListDialog
{
    public CommonRewardVerticalListDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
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

    public void Setup(List<UserResource> resources)
    {
        UnresolvedCall();
        if (w8 == 0) goto B2;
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

    public void Setup(List<UserResource> resources, DialogBase.OpenSE se)
    {
        TailCall(Sekai.CommonRewardVerticalListDialog.Setup);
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
