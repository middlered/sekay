// Sekai.CommonTicketExchangeTabPage
namespace Sekai;

class CommonTicketExchangeTabPage
{
    public CommonTicketExchangeTabPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateCardTicketItemList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CommonTicketExchangeTabPage.GetMaterialExchangeList(/* … */);
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp x21, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B10;

    B7:
        if (x0 == 0) goto B25;

    B8:
        UnresolvedCall();

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B22;

    B10:
        if (x22 == 0) goto B25;
        // cmp x23, #1
        if (ArmCondition.LT) goto B16;
        if (w8 == 0) goto B15;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B9;
        goto B16;

    B15:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B9;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        UserDataManager.GetMaterialExchange(/* … */);
        CommonTicketExchangeTabPage.CreateViewData(/* … */);
        if (w8 == 0) goto B7;
        if (x23 == 0) goto B20;
        if (w8 != 0) goto B7;

    B20:
        if (x21 != 0) goto B8;
        goto B25;

    B22:
        if (x0 == 0) goto B25;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    protected override void CreateItemList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        TailCall(Sekai.CommonTicketExchangeTabPage.CreateCardTicketItemList);

    B8:
        UnresolvedCall();
    }

    private TicketExchangeCell.ViewData CreateViewData(MasterMaterialExchange masterMaterialExchange, UserMaterialExchange userMaterialExchange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterResourceBox(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B9;
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        ExchangeTabPageBase.GetDisplayName(/* … */);
        goto B11;

    B9:
        if (x21 == 0) goto B15;

    B11:
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B16;
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private UniTask ExecuteExchange(int id, int costGroupId)
    {
        // Async MoveNext: 1260 bytes, 77 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.CommonTicketExchangeTabPage.GetExchangeCount x1
        // Async call: Sekai.CommonTicketExchangeTabPage.OnExchangeSucceed x1
        // Async call: Sekai.Service.MaterialExchangeDataService.Exchange x1
        // Generated implementations: 2, 1272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ExecuteExchangeAsync()
    {
        // Async MoveNext: 1228 bytes, 78 blocks, 31 conditional branches.
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private int GetExchangeCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0x24
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #0x70
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B19;
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
        UnresolvedCall();
    }

    private MasterMaterialExchange[] GetMaterialExchangeList()
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMaterialExchangeList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private bool IsMatchFilterMasterMaterialExchange(MasterMaterialExchange masterMaterialExchange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterResourceBox.IsExistDetails);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnClickCell(TicketExchangeCell cell)
    {
        if (x1 == 0) goto B5;
        UnresolvedCall();
        if (x1 == 0) goto B5;
        // cmp w8, #0xc
        // ccmp w8, #9, #4, ne
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.CommonTicketExchangeTabPage.SetupCommonTicketConfirmDialog);

    B4:
        TailCall(Sekai.CommonTicketExchangeTabPage.SetupMultipleExchangeConfirmDialog);

    B5:
        UnresolvedCall();
    }

    private void OnClickConfirmDialogOk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp x20, #1
        if (ArmCondition.LT) goto B11;
        if (w8 == 0) goto B10;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        TailCall(Sekai.CommonTicketExchangeTabPage.ShowSubDialog);

    B10:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B7;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnExchangeSucceed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w8, #9
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        TailCall(Sekai.CommonTicketExchangeTabPage.ShowSubDialog);

    B10:
        UnresolvedCall();
    }

    public override void OnInitialized()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        MaterialExchangeUtility.TryGetMaterialExchangeSummaryWithInCurrentTime(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B14;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmp w0, #6
        if (ArmCondition.NE) goto B7;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B7:
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B12:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        return;

    B14:
        UnresolvedCall();
    }

    public void OnInitializedExchangeHeader(HeaderExtensionBase extension)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B7;
        // cmp w11, w9
        if (ArmCondition.HS) goto B17;
        // cmp w11, w9
        if (ArmCondition.LO) goto B18;

    B5:
        // cmp x9, x8
        UnresolvedCall();
        if (w8 != 0) goto B8;
        goto B19;

    B7:
        UnresolvedCall();
        if (w8 == 0) goto B19;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B9:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B11:
        if (w8 == 0) goto B24;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B26:
        UnresolvedCall();
    }

    protected override void OnSetupListViewCell(ListViewItem item, int index)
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
        if (x21 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B15;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B9:
        if (w8 == 0) goto B23;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        TicketExchangeCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B23:
        UnresolvedCall();
        goto B10;

    B24:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    protected override void SetDataToListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B11;
        UI.ListView.SetContentPosition(/* … */);
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupCommonTicketConfirmDialog(TicketExchangeCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterMaterialExchangeSummary(/* … */);
        if (x0 == 0) goto B10;
        if (x22 != 0) goto B11;

    B10:

    B11:
        UnresolvedCall();
        CallConstructor<CommonTicketExchangeConfirmDialog.ViewData>(/* … */);
        if (x0 == 0) goto B13;
        CommonTicketExchangeConfirmDialog.Setup(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void SetupMultipleExchangeConfirmDialog(MasterMaterialExchange masterMaterialExchange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        ExchangeShopUtility.BuildMultiExchangeData(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        MultipleExchangeDialog.Setup(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void ShowSubDialog(string message, string cueName)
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
        // cmp w8, #0x70
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #0x24
        if (ArmCondition.NE) goto B15;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B16;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B9:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    protected override bool UpdateEndAtInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        MaterialExchangeUtility.GetEndAtTime(/* … */);
        UnresolvedCall();
        Extensions.DateTimeExtenstions.ToDisplayString(/* … */);
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B11:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.GetFormat(/* … */);
        if (x20 == 0) goto B30;
        CallIndirect(x9);
        if (x8 == 0) goto B30;
        // cmp x9, #0
        if (ArmCondition.LE) goto B20;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B23;

    B20:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0
        if (ArmCondition.LE) goto B27;

    B23:
        if (x20 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B30;

    B26:
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        return Result();

    B27:
        if (x20 == 0) goto B30;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x19 == 0) goto B30;
        goto B26;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

}
