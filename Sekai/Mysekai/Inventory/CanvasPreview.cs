// Sekai.Mysekai.Inventory.CanvasPreview
namespace Sekai.Mysekai.Inventory;

class CanvasPreview
{
    public CanvasPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private int GetMaterialCost()
    {
        // Generated implementations: 3, 256 bytes total.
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
        UnresolvedCall();
        CallConstructor<Mysekai.Inventory.CanvasPreview.<>c__DisplayClass52_0>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        // cmp w12, w10
        if (ArmCondition.HS) goto B10;
        // cmp w12, w10
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B26;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B26;

    B10:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B12:
        if (x8 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiMaterialGameCharacterRelationByMaterialId(/* … */);
        if (x0 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterCardMysekaiCanvasBonus(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B26;
        Mysekai.Inventory.CanvasPreview.SetCardPerformance(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.GetMasterMysekaiBlueprintMysekaiCanvasRelation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;
        goto B25;

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private void InitCanvasBonus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B13;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        UIPartsNumberChanger.SetText(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public void Initialize(MasterMysekaiBlueprint blueprint, int craftCount, Action onCrafted, CancellationToken token)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Service.MysekaiCraftService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B12;
        // cmp w8, #0
        if (x0 != 0) goto B13;
        goto B17;

    B12:
        if (x0 == 0) goto B17;

    B13:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B17;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #0
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomButton.SetActive(/* … */);
        Mysekai.Inventory.CanvasPreview.InitCanvasBonus(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void OnCanvasTabSelected(bool isSelected)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnClickApplyButton()
    {
        // Generated implementations: 2, 52 bytes total.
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
        CallConstructor<Mysekai.Inventory.CanvasPreview.<>c__DisplayClass41_0>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        MysekaiUserDataUtility.IsFirstCraft(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B9;
        if (x22 == 0) goto B10;

    B7:
        if (x20 != 0) goto B13;
        goto B15;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B13:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiCanvasFixtureEditModeDialog.Setup);

    B15:
        UnresolvedCall();
    }

    private UniTask OnCloseCreateResponseDialog()
    {
        // Async MoveNext: 1308 bytes, 63 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CardThumbnailViewDataBase..ctor x1
        // Async call: Sekai.CardTotalPowerChangeSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnCountChanged()
    {
        TailCall(Sekai.Mysekai.Inventory.CanvasPreview.SetupMaterialCostList);
    }

    private UniTask OnCraftExecuted(int beforeMysekaiRankTotalExp, bool isFirstCraft)
    {
        // Async MoveNext: 4164 bytes, 265 blocks, 99 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x4
        // Async call: Sekai.HeaderUtility.ShowBackUIScreen x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x2
        // Async call: Sekai.Mysekai.FieldCamera.get_CurrentState x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.OnCloseCreateResponseDialog x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.OnFinishedCardTotalPowerBonusDialog x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.OpenCreateResponseDialog x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.SetActiveScreenButton x2
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x2
        // Async call: Sekai.Mysekai.PlayerAvatarView.ClearAvatarItem x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.UI.Selectable.set_interactable x2
        // Generated implementations: 3, 4184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDrawingTapScreen()
    {
        return;
    }

    private void OnFinishedCardTotalPowerBonusDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateHarvestUserEventData>(/* … */);
        if (x20 == 0) goto B6;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask OpenCreateResponseDialog(int beforeMysekaiRankTotalExp, int afterMysekaiRankTotalExp, bool isFirstCraft)
    {
        // Async MoveNext: 1572 bytes, 81 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.CraftResultSubWindowDialog.Setup x1
        // Async call: Sekai.Mysekai.CraftResultSubWindowDialog.CraftResultData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.GetTexture x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.ResetRotation x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 4, 1604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Release()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose);

    B2:
        UnresolvedCall();
    }

    private UniTask SendCraftApi(bool isFirstCraft)
    {
        // Async MoveNext: 2708 bytes, 156 blocks, 60 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.HeaderUtility.HideBackUIScreen x1
        // Async call: Sekai.HeaderUtility.ShowBackUIScreen x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprints x1
        // Async call: Sekai.Mysekai.Service.MysekaiCraftService.Execute x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x6
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 2820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetActiveScreenButton(bool isActive)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B2:
        UnresolvedCall();
    }

    private UniTask SetCanvas()
    {
        // Async MoveNext: 1660 bytes, 109 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.SetupCanvasAsync x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.SetupCanvasSampleAsync x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.SetupMaterialCostList x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1672 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetCardPerformance(int bonus)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B32;
        if (x22 == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetTotalPowerBy(/* … */);
        if (x8 == 0) goto B32;
        CardUtility.GetTotalPowerBy(/* … */);
        if (x8 == 0) goto B32;
        CardUtility.GetTotalPowerBy(/* … */);
        goto B14;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CardUtility.GetDefaultParameterBy(/* … */);
        if (x8 == 0) goto B32;
        CardUtility.GetDefaultParameterBy(/* … */);
        if (x8 == 0) goto B32;
        CardUtility.GetDefaultParameterBy(/* … */);

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x21 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B30;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B32;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B32;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B30:
        if (x0 == 0) goto B32;
        TailCall(Sekai.UIPartsNumberChanger.SetUpChangeAfterColorFormat);

    B32:
        UnresolvedCall();
    }

    private UniTask SetupCanvasAsync()
    {
        // Async MoveNext: 1120 bytes, 75 blocks, 32 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupCanvasAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SetupCanvasSampleAsync(MasterMysekaiFixture master)
    {
        // Async MoveNext: 1172 bytes, 80 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprint x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1184 bytes total.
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

    private void SetupMaterialCostList(MasterMysekaiBlueprint masterBlueprint)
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
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiMaterialGameCharacterRelation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        Mysekai.Inventory.CanvasPreview.GetMaterialCost(/* … */);
        goto B11;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        Mysekai.Inventory.MaterialCostList.SetupAdditionalMaterial(/* … */);
        if (x8 == 0) goto B15;
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupMaterialCostList(int craftTargetId)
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
        CallConstructor<Mysekai.Inventory.CanvasPreview.<>c__DisplayClass53_0>(/* … */);
        if (x20 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiBlueprints(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        Mysekai.Inventory.CanvasPreview.SetupMaterialCostList(/* … */);
        goto B20;

    B12:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        UnresolvedCall();
    }

    public void ShowNoneObj()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void UpdateMaterialCostList(MasterMysekaiBlueprint masterBlueprint)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Inventory.MaterialCostList.Setup);

    B2:
        UnresolvedCall();
    }

    public UniTask UpdateView(object obj, ContentListType contentListType)
    {
        // Async MoveNext: 1352 bytes, 85 blocks, 39 conditional branches.
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.OnCanvasTabSelected x1
        // Async call: Sekai.Mysekai.Inventory.CanvasPreview.SetCanvas x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 1364 bytes total.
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

    // Generated implementations without a unique parent method: 3.
}
