// Sekai.VirtualLiveShopExchangeConfirmDialog
namespace Sekai;

class VirtualLiveShopExchangeConfirmDialog
{
    public VirtualLiveShopExchangeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ExecuteAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B14;
        if (w10 == 0) goto B6;
        if (x9 == 0) goto B14;
        UnresolvedCall();
        goto B12;

    B6:
        if (x10 == 0) goto B14;
        if (w10 == 0) goto B10;
        if (x9 == 0) goto B14;
        UnresolvedCall();
        goto B12;

    B10:
        if (x9 == 0) goto B14;
        UnresolvedCall();

    B12:
        CallConstructor<PostUserVirtualShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        TailCall(CP.API.APIUtility.SetErrorHandlingMessageChangeHandler);

    B14:
        UnresolvedCall();
    }

    private void OnChangedCell(int index)
    {
        if (x8 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LS) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = VirtualLiveShopExchangeConfirmCell.IsEnough;
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        TailCall(Sekai.VirtualLiveShopExchangeConfirmDialog.ExecuteAPI);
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

    private void OnFinishAPI(APICore<EmptyRequest, UserVirtualShopResponse> param)
    {
        // Async MoveNext: 1544 bytes, 84 blocks, 34 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Common2ButtonDialog.OnClickOK x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OpenAvatarChangedSubWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private void OpenUpdateDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w8, #4
        if (ArmCondition.HI) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Unresolved);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetActivePaidJewel(bool isActive)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetBalloon(bool isEnough)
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
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B22;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x8 == 0) goto B22;
        if (w20 == 0) goto B22;
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B24;
        UIPartsBalloon.set_MessageText(/* … */);
        return;

    B22:
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void SetDialogSize(bool isMultiCost)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        TailCall(Sekai.DialogSetting.SetSize);

    B2:
        UnresolvedCall();
    }

    public void SetUp(VirtualLiveShopCell.ViewData data)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B60;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B60;
        CallIndirect(x9);
        if (w8 == 0) goto B28;
        if (x21 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B10;

    B12:
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B60;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B60;
        if (x8 == 0) goto B60;
        if (x8 == 0) goto B60;
        // cmp w25, w26
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B60;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B60;
        if (w8 == 0) goto B61;
        UnresolvedCall();
        // cmp w25, w26
        PaletteUtility.GetColorCode(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B61;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B61;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B61;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B61;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x22 == 0) goto B60;
        CallIndirect(x9);
        if (x0 == 0) goto B60;
        // cmp w25, w26
        UnityEngine.Behaviour.set_enabled(/* … */);
        VirtualLiveShopExchangeConfirmDialog.SetBalloon(/* … */);
        if (x0 != 0) goto B57;
        goto B60;

    B28:
        if (x21 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B31:
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B31;

    B33:
        if (x0 == 0) goto B60;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B60;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B60;
        VirtualLiveShopExchangeConfirmCell.SetUp(/* … */);
        if (x8 == 0) goto B60;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B60;
        VirtualLiveShopExchangeConfirmCell.SetUp(/* … */);
        if (x0 == 0) goto B60;
        _ = VirtualLiveShopExchangeConfirmCell.IsEnough;
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if (x8 != 0) goto B52;
        goto B44;

    B42:
        if (x0 == 0) goto B60;
        _ = VirtualLiveShopExchangeConfirmCell.IsEnough;
        if (x8 != 0) goto B52;

    B44:
        UnresolvedCall();
        if (x0 == 0) goto B60;
        if (x23 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B62;

    B47:
        if (w8 == 0) goto B61;
        UnresolvedCall();
        if (x23 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B62;

    B50:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B61;
        UnresolvedCall();
        UnresolvedCall();

    B52:
        if (x0 == 0) goto B60;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B60;
        UnresolvedCall();
        if (x0 == 0) goto B60;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x22 == 0) goto B60;
        CallIndirect(x8);
        VirtualLiveShopExchangeConfirmDialog.SetBalloon(/* … */);
        if (x0 == 0) goto B60;

    B57:
        // cmp w8, #0
        DialogSetting.SetSize(/* … */);
        if (x8 == 0) goto B60;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B60;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UIPartsThumbnail get_Thumbnail()
    {
        return Result();
    }

    private void set_Thumbnail(UIPartsThumbnail value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
