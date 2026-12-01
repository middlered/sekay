// Sekai.PresentRewardDialog
namespace Sekai;

class PresentRewardDialog
{
    public PresentRewardDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UI.PresentRewardCell.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void OnCreateCellForUserResource(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w9, w10
        if (ArmCondition.HS) goto B10;
        PresentRewardDialog.ShouldShowCaution(/* … */);
        if (w0 == 0) goto B13;
        goto B14;

    B13:

    B14:
        UI.PresentRewardCell.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    private UniTask SetCellData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x20 == 0) goto B10;

    B6:
        if (x8 == 0) goto B11;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B6;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    private UniTask SetCellDataForUserResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private UniTask SetCellDataInternal(Action<ListViewItem, int> onCreateCell, int itemCount)
    {
        // Async MoveNext: 1812 bytes, 107 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UI.ListView.CreateViewItem x1
        // Async call: Sekai.UI.ListView.SetContentPosition x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1832 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(List<UserPresentData> presents)
    {
        // Async MoveNext: 952 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.PresentRewardDialog.SetCellData x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(UserResource[] resources, HashSet<int> cautionMusicVocalIds, string cautionText)
    {
        // Async MoveNext: 1000 bytes, 60 blocks, 24 conditional branches.
        // Async call: Sekai.PresentRewardDialog.SetCellDataForUserResource x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool ShouldShowCaution(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B8;
        if (x19 == 0) goto B9;
        _ = UserResource.ResourceType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
