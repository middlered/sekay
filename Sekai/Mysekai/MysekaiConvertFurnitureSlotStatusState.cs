// Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureSlotStatusState
{
    public MysekaiConvertFurnitureSlotStatusState(MysekaiConvertFurnitureSlotModel[] slotModels, MysekaiConvertFurnitureSlotView slotView, Action<MysekaiConvertFurnitureSlotModel> onSelectedSlot, Action<MysekaiConvertFurnitureSlotModel> onShortenSlot)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B6:
        SoundManager.StopEnvironmentSE(/* … */);
        if (x20 == 0) goto B14;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B14;
        Mysekai.MysekaiConvertFurnitureSlotCellView.Dispose(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear);

    B14:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        // Generated implementations: 2, 36 bytes total.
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B29;
        Mysekai.MysekaiConvertFurnitureSlotView.Setup(/* … */);
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 == 0) goto B13;
        if (x22 == 0) goto B14;

    B10:
        if (w8 == 0) goto B17;

    B11:
        if (x23 != 0) goto B21;
        goto B18;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B10;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = Mysekai.MysekaiConvertFurnitureSlotStatusState.IsProcessing;
        _ = Mysekai.MysekaiConvertFurnitureSlotStatusState.IsProcessing;
        if (w8 == 0) goto B27;
        if (x0 == 0) goto B29;
        Mysekai.MysekaiConvertFurnitureSlotView.PlayAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        TailCall(Sekai.SoundManager.PlayEnvironmentSE);

    B27:
        if (x0 == 0) goto B29;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotView.PauseAnimation);

    B29:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    private void OnSelectedSlot(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnShortenSlot(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnUpdate()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotStatusState.UpdateSlot);
    }

    public UniTask PlayConvertStartAsync(int slotId)
    {
        // Async MoveNext: 1128 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayShortenAsync(int slotId, float currentProgress)
    {
        // Async MoveNext: 1120 bytes, 65 blocks, 29 conditional branches.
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

    public UniTask PlaySlotReceiveAsync(int slotId, float fromProgress, float toProgress)
    {
        // Async MoveNext: 1120 bytes, 65 blocks, 29 conditional branches.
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

    public void SetNeedsUpdateSlot(int slotId, bool needs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void SetupAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotView.SetupAnimation);

    B2:
        UnresolvedCall();
    }

    private void StartTradingSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlayEnvironmentSE);

    B4:
        UnresolvedCall();
    }

    private void StopTradingSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.StopEnvironmentSE);

    B4:
        UnresolvedCall();
    }

    private void UpdateSlot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B7;

    B5:
        Mysekai.MysekaiConvertFurnitureSlotView.UpdateSlotView(/* … */);

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B12;

    B7:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp w8, #0, #4, ne
        if (ArmCondition.EQ) goto B6;
        Mysekai.MysekaiConvertFurnitureSlotModel.SetupSlotState(/* … */);
        if (x0 != 0) goto B5;
        goto B26;

    B12:
        _ = Mysekai.MysekaiConvertFurnitureSlotStatusState.IsProcessing;
        if (w21 != 0) goto B19;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B26;
        Mysekai.MysekaiConvertFurnitureSlotView.PlayAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        SoundManager.PlayEnvironmentSE(/* … */);
        goto B25;

    B19:
        // cmp w21, #0
        if ((w8 & (1UL << 0)) != 0) goto B25;
        if (x0 == 0) goto B26;
        Mysekai.MysekaiConvertFurnitureSlotView.PauseAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        SoundManager.StopEnvironmentSE(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private bool get_IsProcessing()
    {
        // Generated implementations: 1, 36 bytes total.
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
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

}
