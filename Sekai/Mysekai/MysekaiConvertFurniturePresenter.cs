// Sekai.Mysekai.MysekaiConvertFurniturePresenter
namespace Sekai.Mysekai;

class MysekaiConvertFurniturePresenter
{
    public MysekaiConvertFurniturePresenter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UserResource[] CalculateSameResourcesQuantity(UserResource[] userResources)
    {
        // Generated implementations: 3, 612 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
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
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private void ChangeView(MysekaiConvertFurniturePresenter.ViewType viewType)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;
        if (w20 != 0) goto B6;
        Mysekai.MysekaiConvertFurniturePresenter.ClearOnBackUIScreenOverride(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiConvertFurniturePresenter.SetOnBackUIScreenOverride(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private void ClearOnBackUIScreenOverride()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void ConfirmConvertStart(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertStartConfirmViewModel>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiConvertStartConfirmDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private UniTask ConvertReceiveProcessAsync(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Async MoveNext: 4476 bytes, 270 blocks, 113 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurniturePresenter.ShowConvertSlotLockExpiredPassDialog x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurnitureSlotModel..ctor x1
        // Async call: Sekai.Mysekai.MysekaiConvertUtility.ExecuteMysekaiConvertReceiveAPIAsync x1
        // Async call: Sekai.Mysekai.MysekaiConvertUtility.GetConvertReceivableCount x1
        // Async call: Sekai.Mysekai.MysekaiConvertUtility.ShowPossessionOverLimitDialog x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x2
        // Generated implementations: 2, 4488 bytes total.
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

    private void ConvertStartProcess(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiConvertUtility.IsExtendedSlotByMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        Mysekai.MysekaiConvertUtility.GetOnceConvertibleCount(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B14;
        if (x19 == 0) goto B20;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B16;

    B10:
        TailCall(Sekai.Mysekai.MysekaiConvertFurniturePresenter.ShowConvertUpperLimitPassDialog);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B14:
        TailCall(Sekai.Mysekai.MysekaiConvertFurniturePresenter.ShowConvertNotExpiredPassDialog);

    B15:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B10;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private UniTask ConvertStartProcessAsync(int convertSlotId, IMysekaiConvertItemModel convertItemModel)
    {
        // Async MoveNext: 1800 bytes, 99 blocks, 43 conditional branches.
        // Async call: Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurniturePresenter.ClearOnBackUIScreenOverride x1
        // Async call: Sekai.Mysekai.MysekaiConvertUtility.ExecuteMysekaiConvertStartAPIAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x2
        // Generated implementations: 2, 1812 bytes total.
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

    public void Dispose()
    {
        Mysekai.MysekaiConvertFurniturePresenter.ClearOnBackUIScreenOverride(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.MysekaiConvertFurnitureSlotStatusState.Dispose(/* … */);

    B2:
        if (x19 == 0) goto B6;
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B10:
        UnresolvedCall();
    }

    private void HideAll()
    {
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B9:
        UnresolvedCall();
    }

    public void Initialize()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertFurniturePresenter.SetupViewStateMachine);
    }

    public void LoadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundle(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotView.SetupAnimation);

    B6:
        UnresolvedCall();
    }

    private void OnClickOkShortenSlot(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnSelectedSlot(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w9, #2
        if (ArmCondition.LO) goto B8;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotView.ShowUnlockSlotBalloon);

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B11:
        return;

    B12:
        if (x21 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B17;
        Mysekai.MysekaiConvertFurnitureItemSelectView.Setup(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFurniturePresenter.ChangeView);

    B17:
        UnresolvedCall();
    }

    private void OnShortenSlot(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureShortenDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private UniTask PlayBlueprintLotteryAnimationAsync(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Async MoveNext: 1408 bytes, 75 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase.Setup x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x2
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1440 bytes total.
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

    private UniTask PlayRecordLotteryAnimationAsync(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Async MoveNext: 1408 bytes, 75 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase.Setup x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x2
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1440 bytes total.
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

    private void SetOnBackUIScreenOverride(Action<bool> onBackUIScreenOverride)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B9;

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup()
    {
        Mysekai.MysekaiConvertFurniturePresenter.HideAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        Mysekai.MysekaiConvertFurniturePresenter.ClearOnBackUIScreenOverride(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void SetupViewStateMachine()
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

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiConvertUtility.CreateConvertFurnitureSlotModels(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFurnitureSlotStatusState>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private UniTask ShortenSlotProcessAsync(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Async MoveNext: 1880 bytes, 117 blocks, 48 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiConvertUtility.ExecuteMysekaiConvertShortenAPIAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x2
        // Generated implementations: 2, 1892 bytes total.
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

    private void ShowConvertNotExpiredPassDialog()
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowConvertSlotLockExpiredPassDialog()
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

    private void ShowConvertUpperLimitPassDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B6;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void ShowCrystalShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.PushUIScreen(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private UniTask ShowGetResourceDialogAsync(UserResource[] userResources, bool isReceivedAll)
    {
        // Async MoveNext: 1488 bytes, 76 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.MysekaiConvertFurniturePresenter.CalculateSameResourcesQuantity x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x2
        // Async call: Sekai.ScreenManager.EnableTapScreen x2
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1520 bytes total.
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

    private void UnloadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.DisposeImmediate);

    B4:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B4:
        UnresolvedCall();
    }

}
