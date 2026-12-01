// Sekai.RankLiveRewardDialog
namespace Sekai;

class RankLiveRewardDialog
{
    public RankLiveRewardDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnClickCell(RankLiveRewardData.Setting setting)
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B14;
        Common1ButtonDialog.SetMessageBodyText(/* … */);
        TailCall(Sekai.CommonRewardVerticalListDialog.Setup);

    B14:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w10, w9
        if (ArmCondition.LO) goto B14;
        // cmp x8, x1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 != 0) goto B12;
        goto B13;

    B9:
        if (x0 == 0) goto B13;
        // cmp w8, w9
        if (ArmCondition.NE) goto B12;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        RankLive.RankLiveRewardCell.Setup(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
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
        // cmp x8, x1
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.RankLive.RankLiveRewardCell.Initialize);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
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

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B12:
        UnresolvedCall();
    }

    public void SetContentIndex()
    {
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.RectOffset.top;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Common1ButtonDialog.Open);

    B4:
        UnresolvedCall();
    }

    public UniTask Setup(MasterRankMatchSeason season)
    {
        // Async MoveNext: 1760 bytes, 104 blocks, 40 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.RankLive.Data.RankLiveRewardData.Create x1
        // Async call: Sekai.RankLiveRewardDialog.SetCellData x1
        // Async call: Sekai.ScreenLayerNetworkIndicator.HideCover x1
        // Async call: Sekai.ScreenLayerNetworkIndicator.ShowCover x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1780 bytes total.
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

}
