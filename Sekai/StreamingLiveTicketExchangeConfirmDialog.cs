// Sekai.StreamingLiveTicketExchangeConfirmDialog
namespace Sekai;

class StreamingLiveTicketExchangeConfirmDialog
{
    public StreamingLiveTicketExchangeConfirmDialog()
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
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B4:
        return;

    B5:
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

    B2:
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LS) goto B11;
        if (x19 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B8;

    B7:
        return;

    B8:
        if (x20 == 0) goto B10;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        TailCall(Sekai.UI.TicketItemCell.Setup);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void OnInstantiateItem(ListViewItem item)
    {
        return;
    }

    private void SetBalloon(Nullable<long> endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        UIPartsBalloon.set_Enable(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B15:
        return;

    B16:
        if (x0 == 0) goto B25;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        WordingManager.Get(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B25;
        UIPartsBalloon.set_MessageText(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public UniTaskVoid Setup(StreamingLiveTicketExchangeConfirmDialog.ViewData[] viewData, int costAmount, int possessionAmount, ResourceType resourceType, int resourceId, bool canExchange, Nullable<int> paidPossession, Nullable<long> endAt)
    {
        // Async MoveNext: 1320 bytes, 67 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: ImprovedLinq.Count<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x2
        // Async call: Sekai.StreamingLiveTicketExchangeConfirmDialog.AdjustSize x1
        // Async call: Sekai.StreamingLiveTicketExchangeConfirmDialog.SetBalloon x1
        // Async call: Sekai.StreamingLiveTicketExchangeConfirmDialog.SetupListView x1
        // Async call: Sekai.StreamingLiveTicketExchangeConfirmDialog.SetupViewByPossessionStatus x1
        // Async call: Sekai.StreamingLiveTicketExchangeConfirmDialog.UpdateListViewScrollable x1
        // Async call: Sekai.UIPartsUseResourceAmount.Setup x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: TMPro.TMP_Text.set_fontSize x1
        // Generated implementations: 2, 1332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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

    private void SetupViewByPossessionStatus(bool hasEnoughCost, ResourceType resourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B10;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B25;
        TailCall(Sekai.UIPartsCheckBox.set_Check);

    B10:
        if (w8 == 0) goto B14;
        WordingManager.Get(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B15;

    B12:
        if (x0 != 0) goto B18;
        goto B25;

    B14:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        // cmp w21, #1
        if (ArmCondition.NE) goto B12;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B25;

    B18:
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B25;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        TailJumpIndirect(x3);

    B25:
        UnresolvedCall();
    }

    private void UpdateListViewScrollable(bool hasEnoughCost)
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
        // cmp w19, #0
        // fcmp s0, s1
        return;

    B9:
        UnresolvedCall();
    }

}
