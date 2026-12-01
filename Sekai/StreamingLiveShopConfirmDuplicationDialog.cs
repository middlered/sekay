// Sekai.StreamingLiveShopConfirmDuplicationDialog
namespace Sekai;

class StreamingLiveShopConfirmDuplicationDialog
{
    public StreamingLiveShopConfirmDuplicationDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void AdjustSize(int itemCount)
    {
        // cmp w1, #2
        if (ArmCondition.GE) goto B19;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp w8, #0
        DialogSizeFitter.Setup(/* … */);
        if (x20 == 0) goto B11;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.RectOffset.set_top);

    B19:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        // cmp w8, #0
        DialogSizeFitter.Setup(/* … */);
        if (x19 == 0) goto B11;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B11:
        UnresolvedCall();
    }

    private void InitializeDialogState(bool hasEnoughCost)
    {
        if (w1 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickHasReadTermsOfServiceCheckBox(bool hasReadTos)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private void OnClickTermsOfServiceButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = StreamingLive.Utility.StreamingLiveUtility.StreamingLiveUseGuideLinePath;
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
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
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B18;
        // cmp w9, w20
        if (ArmCondition.LS) goto B19;
        if (x21 == 0) goto B18;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.TicketItemCell.Setup);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void OnInstantiateItem(ListViewItem item)
    {
        return;
    }

    public UniTaskVoid Setup(StreamingLiveTicketExchangeConfirmDialog.ViewData[] showResouecese)
    {
        // Async MoveNext: 932 bytes, 53 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: ImprovedLinq.Count<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.StreamingLiveShopConfirmDuplicationDialog.AdjustSize x1
        // Async call: Sekai.StreamingLiveShopConfirmDuplicationDialog.SetupListView x1
        // Async call: Sekai.StreamingLiveShopConfirmDuplicationDialog.UpdateListViewScrollable x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 944 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void SetupListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B7:
        UnresolvedCall();
    }

    private void UpdateListViewScrollable()
    {
        if (x8 == 0) goto B9;
        if (x10 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectOffset.top;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.RectOffset.bottom;
        if (x9 == 0) goto B9;
        if (x8 == 0) goto B9;
        // fcmp s0, s1
        return;

    B9:
        UnresolvedCall();
    }

}
