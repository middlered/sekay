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
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    private UniTask SetCellData()
    {
        // Async MoveNext: 1984 bytes, 118 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UI.ListView.CreateViewItem x1
        // Async call: Sekai.UI.ListView.SetContentPosition x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(List<UserPresentData> presents)
    {
        // Async MoveNext: 1112 bytes, 62 blocks, 28 conditional branches.
        // Generated implementations: 2, 1124 bytes total.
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

}
