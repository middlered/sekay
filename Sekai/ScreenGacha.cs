// Sekai.ScreenGacha
namespace Sekai;

class ScreenGacha
{
    public ScreenGacha()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyColorfulWishListContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenGacha.IsWishListSelected(/* … */);
        if (w0 == 0) goto B4;
        TailCall(Sekai.ScreenGacha.ApplyNormalGachaContent);

    B4:
        if (x8 == 0) goto B24;
        // cmp w8, #0
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void ApplyNormalGachaContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void ApplyRecollectionGachaContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void ApplyWishListContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        UI.UIPartsCommonButton.SetWordingKey(/* … */);
        ScreenGacha.UpdateWishListBalloon(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UIPartsBalloon.set_Enable(/* … */);
        ScreenGacha.UpdateColorfulSelectWishListBalloon(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    private void ChangeActiveWishListContent()
    {
        if (x8 == 0) goto B9;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;
        TailCall(Sekai.ScreenGacha.ApplyColorfulWishListContent);

    B3:
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        TailCall(Sekai.ScreenGacha.ApplyWishListContent);

    B5:
        if (x0 == 0) goto B9;
        MasterGachaModel.HasSelectedCardBonus(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.ScreenGacha.ApplyRecollectionGachaContent);

    B8:
        TailCall(Sekai.ScreenGacha.ApplyNormalGachaContent);

    B9:
        UnresolvedCall();
    }

    public void ExecuteSpinGacha(int gachaBehaviorId)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenGacha.<>c__DisplayClass31_0>(/* … */);
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        ScreenGacha.OnClickSpinButtonCell(/* … */);
        return;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    private string GetEndAtText(MasterGacha masterGacha)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x19 == 0) goto B36;
        if (w8 == 0) goto B10;
        if (x21 == 0) goto B11;

    B5:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B6;

    B14:
        _ = MasterGacha.GetEndAt;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B21:
        if (w8 == 0) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B24:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B27:
        // cmp w8, #2
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B30:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B33:
        // cmp w8, #4
        if (ArmCondition.LS) goto B35;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsColorfulSelectGacha()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsSelectGacha()
    {
        if (x8 == 0) goto B4;
        // cmp w9, #0
        if (ArmCondition.LE) goto B3;
        return Result();

    B3:
        // cmp w8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsWishListSelected()
    {
        // Generated implementations: 2, 96 bytes total.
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

    B2:
        if (x9 == 0) goto B16;
        // cmp w10, #1
        if (ArmCondition.LT) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w9, w8
        if (ArmCondition.GE) goto B15;
        return Result();

    B9:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;
        if (x8 == 0) goto B16;
        // cmp w9, w8
        if (ArmCondition.GE) goto B15;
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private void OnCallBackResponcePutUserGachaAPI(APICore<UserGachaRequest, UserGachaResponse> param)
    {
        // Async MoveNext: 2320 bytes, 138 blocks, 53 conditional branches.
        // Async call: AdjustManager.TrackEvent x1
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.FirebaseAnalyticsUtility.TrackEvent x1
        // Async call: Sekai.GachaUtility.CheckReSpinGachaBehavior x1
        // Async call: Sekai.GachaUtility.TransitionSpinAnimation x1
        // Async call: Sekai.Purchase.PurchaseManager.Refund x1
        // Async call: Sekai.ScreenGacha.UpdateUserDataDisplay x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Int32.ToString x2
        // Generated implementations: 4, 2508 bytes total.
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

    private void OnClickColorfulSelectWishList()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B11;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B11;
        ScreenLayerColorfulWishList.RegistrationOnFinishAPICallback(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void OnClickMemberDetailButton()
    {
        // Async MoveNext: 984 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.GachaMemberDetailDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickOKBySelectedPreciousGiftDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        ScreenManager.GetActiveDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x20 == 0) goto B15;
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        TailCall(Sekai.ScreenGacha.ShowGiftNotSelectConfirmDialog);

    B15:
        UnresolvedCall();
    }

    private void OnClickOKUseCurrencyDialog(bool isPaidFirstUse, MasterGachaBehavior master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B14;
        if (x0 == 0) goto B26;
        _ = MasterGacha.Type;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        GachaUtility.GetBeginnerGachaEndTime(/* … */);
        if (x0 == 0) goto B26;
        if (w8 == 0) goto B20;

    B7:
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B8:
        GachaUtility.IsRequiredColorfulPassV2Gacha(/* … */);
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B26;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B12:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.GachaUtility.ExecuteSpinAPI);

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (w8 == 0) goto B23;

    B16:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B24;
        goto B26;

    B18:
        if (x0 == 0) goto B26;
        if (w8 != 0) goto B7;

    B20:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B21:
        TailCall(Sekai.ScreenGacha.ShowGachaExpiredDialog);

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;

    B24:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B25:
        TailCall(Sekai.ScreenGacha.ShowColorfulPassGachaExpiredDialog);

    B26:
        UnresolvedCall();
    }

    public void OnClickRatioButton()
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
        TailCall(Sekai.GachaProvisionRateDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickShowGiftSelectButton()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGiftGachaExchange(/* … */);
        if (x0 == 0) goto B13;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B14;
        goto B24;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;

    B14:
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGiftGachaExchangesByGachaId(/* … */);
        if (w8 == 0) goto B17;
        goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (x23 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B24;
        PreciousGachaGiftSelectDialog.SetUp(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void OnClickSpinButtonCell(MasterGachaBehavior master)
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

    B2:
        if (x0 == 0) goto B18;
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;

    B4:
        _ = MasterGacha.Type;
        // cmp w0, #3
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x0 == 0) goto B13;

    B8:
        TailCall(Sekai.ScreenGacha.ShowUseCurrencyDialog);

    B9:
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        ScreenGacha.IsWishListSelected(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x0 != 0) goto B4;
        goto B18;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B17:
        TailCall(Sekai.ScreenGacha.ShowRemindWishListDialog);

    B18:
        UnresolvedCall();
    }

    private void OnClickWishList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x8 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B11;

    B6:
        UnresolvedCall();
        if (x20 == 0) goto B11;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B11;
        ScreenLayerWishList.RegistrationOnFinishAPICallback(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Unresolved);
    }

    public void SetContentIndex(int index)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.PageCarousel.ChangeCell);

    B2:
        UnresolvedCall();
    }

    public void SetUp(MasterGachaModel model, GachaAssetMeta meta, int contentIndex)
    {
        // Async MoveNext: 1824 bytes, 143 blocks, 47 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.AssetBundleNames.GetGachaLogoName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.GachaBonusItemReceivableDoubleGauge.Setup x1
        // Async call: Sekai.MasterGachaModel.HasSelectedCardBonus x1
        // Async call: Sekai.MasterGachaModel.get_Id x1
        // Async call: Sekai.ScreenGacha.ChangeActiveWishListContent x1
        // Async call: Sekai.ScreenGacha.GetEndAtText x1
        // Async call: Sekai.ScreenGacha.SetupGachaCeilItem x1
        // Async call: Sekai.ScreenGacha.SetupGiftGachaContents x1
        // Async call: Sekai.ScreenGacha.UpdateUserDataDisplay x1
        // Async call: Sekai.UI.PageCarousel.Setup x1
        // Async call: Sekai.UIUtility.GetHoldedAspectScaleSize x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x4
        // Async call: UnityEngine.RectTransform.get_rect x2
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x2
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void SetupGachaCeilItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x21 == 0) goto B14;
        UI.UITextureLoader.LoadSync(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x21 == 0) goto B14;
        CallIndirect(x9);

    B12:
        if (x0 == 0) goto B14;
        // cmp x20, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    private void SetupGiftGachaContents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = MasterGacha.Type;
        // cmp w0, #3
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B27;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x20 == 0) goto B27;
        // cmp x0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UserDataManager.GetUserGiftGachaWishByGachaId(/* … */);
        if (x20 == 0) goto B27;
        // cmp x0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B22:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.GameObject.SetActive);

    B27:
        UnresolvedCall();
    }

    private void ShowColorfulPassGachaExpiredDialog()
    {
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 != 0) goto B12;
        goto B22;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B22;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B14:
        if (w8 == 0) goto B20;

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B16:
        if (x19 == 0) goto B22;

    B17:
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B21:
        UnresolvedCall();
        if (x19 != 0) goto B17;

    B22:
        UnresolvedCall();
    }

    private void ShowGachaExpiredDialog()
    {
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x24 == 0) goto B9;

    B6:
        if (x20 != 0) goto B12;
        goto B19;

    B8:
        UnresolvedCall();
        if (x24 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B12:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B16:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        TailCall(Sekai.Common1ButtonDialog.SetWordingText);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowGiftNotSelectConfirmDialog()
    {
        // Generated implementations: 1, 188 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<ScreenGacha.<>c__DisplayClass46_0>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.GetActiveDialog<object>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ShowGiftSelectConfirmationDialog(Nullable<int> selectResourceBoxId)
    {
        // Generated implementations: 3, 644 bytes total.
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
        CallConstructor<ScreenGacha.<>c__DisplayClass45_0>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.GetActiveDialog<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<ScreenGacha.<>c__DisplayClass45_1>(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGiftGachaExchangesByGachaId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B27;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B27;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;
        ScreenManager.InstantiateDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        SelectedPreciousGiftDialog.Setup(/* … */);
        CallIndirect(x9);
        return;

    B26:
        TailCall(Sekai.ScreenGacha.ShowGiftNotSelectConfirmDialog);

    B27:
        UnresolvedCall();
    }

    private void ShowRemindWishListDialog()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowUseCurrencyDialog(MasterGachaBehavior master)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterGachaBehavior.CostResourceType;
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B31;
        GachaUtility.GetLowerCostThen(/* … */);
        GachaUtility.GetLowerCostThen(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B31;
        if (x21 == 0) goto B16;

    B11:
        if (x0 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B17;
        GachaUtility.TryGetSpinLimitText(/* … */);
        if (w0 == 0) goto B17;
        // cmp w8, w9
        if (ArmCondition.GE) goto B17;
        GachaUtility.GetLowerCostThen(/* … */);
        if (x21 != 0) goto B11;

    B16:
        UnresolvedCall();

    B17:
        // cmp w8, w9
        if (ArmCondition.NE) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        goto B30;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:

    B31:
        _ = MasterGachaBehavior.CostResourceType;
        // cmp w0, #0x3e8
        if (ArmCondition.NE) goto B34;
        if (w22 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        GachaUtility.ShowFreeGachaConfirmDialog(/* … */);
        return;

    B34:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        GachaUtility.ShowUseCurrencyDialog(/* … */);
        return;
    }

    private void ToCrystalShop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private UniTask Unload(MasterGacha master)
    {
        // Async MoveNext: 208 bytes, 10 blocks, 6 conditional branches.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Unload()
    {
        // Async MoveNext: 984 bytes, 60 blocks, 27 conditional branches.
        // Async call: Sekai.ScreenGacha.Unload x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateColorfulSelectWishListBalloon()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (x0 == 0) goto B11;

    B9:
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    private void UpdateUserDataDisplay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B37;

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
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B6:
        _ = MasterGacha.GachaBehaviorsByGroupFilters;
        if (x0 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B9:
        if (x9 == 0) goto B37;
        // cmp w9, #1
        if (ArmCondition.LT) goto B13;
        ScreenGacha.IsWishListSelected(/* … */);
        if (w0 == 0) goto B34;

    B13:
        // cmp x27, w8, uxtw
        if (ArmCondition.HS) goto B38;
        GachaUtility.ExistSpinLimit(/* … */);
        if (w0 == 0) goto B20;
        GachaUtility.TryGetRemainSpinCount(/* … */);
        if (w0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.GT) goto B20;
        if (x23 == 0) goto B37;
        // cmp w8, #2
        if (ArmCondition.LT) goto B20;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B20:
        if (x0 == 0) goto B37;
        // cmp w21, w8
        if (ArmCondition.LT) goto B26;
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        GachaSpinButtonCell.SetUp(/* … */);

    B28:
        // cmp x27, w8, sxtw
        if (ArmCondition.LT) goto B9;
        goto B34;

    B30:
        goto B34;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.SetActive(/* … */);

    B34:
        if (x0 == 0) goto B37;
        // cmp w21, w8
        if (ArmCondition.LT) goto B31;
        return;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private void UpdateWishListBalloon()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (x0 == 0) goto B11;

    B9:
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 != 0) goto B9;

    B11:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
