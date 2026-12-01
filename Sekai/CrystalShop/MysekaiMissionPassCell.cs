// Sekai.CrystalShop.MysekaiMissionPassCell
namespace Sekai.CrystalShop;

class MysekaiMissionPassCell
{
    public MysekaiMissionPassCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private List<MasterMysekaiLiveMissionRewardMysekaiFixture> CreateRewardFixtures()
    {
        // Generated implementations: 2, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMysekaiLiveMissionRewardMysekaiFixtureAll(/* … */);
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private List<SDGameCharacterIconConfiguration> CreateRewardGameCharacters(int groupId)
    {
        // Generated implementations: 1, 168 bytes total.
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
        if (w20 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMysekaiLiveMissionRewardGameCharacter(/* … */);
        if (x19 == 0) goto B16;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B14;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 != 0) goto B17;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        return Result();

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 != 0) goto B5;

    B16:
        UnresolvedCall();
    }

    private MasterMysekaiLiveMissionRewardMysekaiFixture GetRewardFixture(int index)
    {
        // Generated implementations: 1, 48 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, w21
        if (ArmCondition.LE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiLiveMissionRewardGameCharacter>(/* … */);

    B6:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x19 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void OnSelectCell(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B9;
        CrystalShop.MysekaiMissionPassCell.GetRewardFixture(/* … */);
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiBlueprint3DPreview.SetupAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B22:
        UnresolvedCall();
    }

    private void ResetTime()
    {
        return;
    }

    private void SetEnableScroll(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SetDraggable);

    B8:
        UnresolvedCall();
    }

    public UniTask Setup(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, Action onClickDetailButton)
    {
        // Async MoveNext: 2844 bytes, 166 blocks, 56 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.CreateRewardFixtures x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.GetRewardFixture x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.SetEnableScroll x2
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.SetupAlreadyPurchased x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.SetupCharacterScrollView x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.SetupDiscountView x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.SetupItemResetType x1
        // Async call: Sekai.CrystalShop.MysekaiMissionPassCell.SetupNormalView x1
        // Async call: Sekai.CrystalShop.ShopBaseCell.LoadAsset x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiMissionPass x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprint x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: Sekai.PaletteUtility.GetColorCode x1
        // Async call: Sekai.SetPurchaseView.Initialize x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x2
        // Async call: UnityEngine.UI.Image.set_sprite x1
        // Generated implementations: 3, 2932 bytes total.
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

    private void SetupAlreadyPurchased(LiveMissionPassItemDataSettings data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x0 == 0) goto B29;

    B6:
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B29;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B10:
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x0 == 0) goto B29;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B29;
        UIPartsDiscountableBuyButton.Initialize(/* … */);
        if (x0 == 0) goto B29;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        if (x0 == 0) goto B29;
        TailCall(Sekai.UIPartsDiscountableBuyButton.SetEnable);

    B21:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B23:
        if (w8 == 0) goto B32;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B6;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;
    }

    private void SetupButtons(Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, Action onClickDetailButton, LiveMissionPassItemDataSettings data)
    {
        if (x3 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        CrystalShop.MysekaiMissionPassCell.SetupDiscountView(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B3:
        // cmp w9, #2
        if (ArmCondition.NE) goto B5;
        CrystalShop.MysekaiMissionPassCell.SetupAlreadyPurchased(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        CrystalShop.MysekaiMissionPassCell.SetupNormalView(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B6:
        UnresolvedCall();
    }

    private void SetupCharacterScrollView(int groupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        CrystalShop.MysekaiMissionPassCell.CreateRewardGameCharacters(/* … */);
        if (x0 == 0) goto B8;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.UpdateData(/* … */);
        if (x0 == 0) goto B8;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.FancyScrollView.CharacterIconFancyScroll.SetOnUpdateSelectionCallback);

    B8:
        UnresolvedCall();
    }

    private void SetupDiscountView(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B15;
        UIPartsDiscountableBuyButton.Initialize(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        TailCall(Sekai.CrystalShop.MysekaiMissionPassCell.SetupProductStatus);

    B15:
        UnresolvedCall();
    }

    private void SetupItemResetType(LiveMissionPassItemDataSettings data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B14;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B14;
        UIPartsBalloon.set_Enable(/* … */);
        return;

    B12:
        if (x20 == 0) goto B14;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B14:
        UnresolvedCall();
    }

    private void SetupNormalView(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting, bool, WebviewPageType> onClickPurchaseButton, UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B8;
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void SetupProductStatus(UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus, BillingProductStatusEnum productStatus)
    {
        // cmp w8, #1
        if (ArmCondition.HI) goto B4;
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 != 0) goto B7;
        goto B10;

    B4:
        if (x0 == 0) goto B10;
        // cmp w1, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B10;

    B7:
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B10:
        UnresolvedCall();
    }

    private UniTask SetupRewardBlueprintName(int index)
    {
        // Async MoveNext: 1580 bytes, 100 blocks, 39 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.UI.UIPartsMarquee.Init x1
        // Async call: Sekai.UI.UIPartsMarquee.NeedsMarqueeMoveWidth x1
        // Async call: Sekai.UI.UIPartsMarquee.set_EnableMarquee x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 3, 1620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Input.GetMouseButtonDown(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.Input.GetTouch(/* … */);
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Camera.main;
        if (x0 == 0) goto B26;
        UnityEngine.Camera.ScreenPointToRay(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Physics2D.Raycast(/* … */);
        UnityEngine.RaycastHit2D.op_Implicit(/* … */);
        if (w0 == 0) goto B17;
        _ = UnityEngine.RaycastHit2D.collider;
        if (w9 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B17;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        _ = UnityEngine.RaycastHit2D.collider;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.Object.GetInstanceID(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.Object.GetInstanceID(/* … */);
        // cmp w20, w0
        if (ArmCondition.NE) goto B17;
        goto B25;

    B17:
        UnityEngine.Input.GetMouseButtonUp(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        _ = UnityEngine.Time.deltaTime;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B25;

    B31:
        _ = UnityEngine.Time.deltaTime;
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B21:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B25;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B26;
        CallIndirect(x10);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

}
