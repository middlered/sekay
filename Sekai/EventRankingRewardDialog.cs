// Sekai.EventRankingRewardDialog
namespace Sekai;

class EventRankingRewardDialog
{
    public EventRankingRewardDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private void OnClickCell(EventRankingRewardData.Setting setting)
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

    private void OnCreateCell(ListViewItem item, int listIndex)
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
        // cmp w8, w1
        if (ArmCondition.NE) goto B12;

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        EventRanking.Cell.EventRankingRewardCell.Setup(/* … */);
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
        TailCall(Sekai.EventRanking.Cell.EventRankingRewardCell.Initialize);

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

    private UniTask SetCellData()
    {
        // Async MoveNext: 1000 bytes, 54 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.UI.ListView.CreateViewItem x1
        // Async call: Sekai.UI.ListView.SetContentPosition x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetContentIndex(EventRankingCellType type)
    {
        // cmp w1, #1
        if (ArmCondition.NE) goto B2;
        goto B3;

    B2:

    B3:
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectOffset.top;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        UI.ListView.SetContentPosition(/* … */);
        TailCall(Sekai.Common1ButtonDialog.Open);

    B7:
        UnresolvedCall();
    }

    public UniTask SetupAsync(int eventId, int rank, EventRankingCellType type, EventRankingRewardData eventRankingRewardData, Nullable<int> gameCharacterId)
    {
        // Async MoveNext: 2736 bytes, 167 blocks, 78 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.EventRanking.Data.EventRankingRewardData.Create x1
        // Async call: Sekai.EventRankingRewardDialog.SetupWorldBloomChapterRewardHeadLine x1
        // Async call: Sekai.ScreenLayerNetworkIndicator.HideCover x1
        // Async call: Sekai.ScreenLayerNetworkIndicator.ShowCover x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2756 bytes total.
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

    private void SetupWorldBloomChapterRewardHeadLine(int eventId, Nullable<int> gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterEvent(/* … */);
        WorldBloomChapterUtility.IsOpenWorldBloomEvent(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        WorldBloomChapterUtility.IsFinalChapterEvent(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;

    B11:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B12:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        WorldBloomChapterUtility.GetChapterByEventIdAndGameCharacterId(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        EventRanking.WorldBloomChapterRewardHeadLine.Setup(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        goto B11;

    B17:
        UnresolvedCall();
    }

}
