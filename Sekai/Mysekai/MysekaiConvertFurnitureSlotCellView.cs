// Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureSlotCellView
{
    public MysekaiConvertFurnitureSlotCellView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B4;
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.Dispose(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        if (x20 == 0) goto B4;
        UnresolvedCall();
        Mysekai.MysekaiConvertFixtureSlotCellButtonView.DisposeImage(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    private void OnChangedState(MysekaiConvertSlotState slotState)
    {
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.SetupView);
    }

    private void OnSelected()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnShortenSlot()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public UniTask PlayConvertStartAsync()
    {
        // Async MoveNext: 1192 bytes, 71 blocks, 31 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView.PlayConvertStart x1
        // Async call: Sekai.Mysekai.MysekaiConvertFixtureSlotCellTimerView.PlayConvertStart x1
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayReceiveAsync(float fromProgress, float toProgress)
    {
        // Async MoveNext: 1116 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayShortenAsync(float currentProgress)
    {
        // Async MoveNext: 1116 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RefreshView()
    {
        if (x0 == 0) goto B15;
        if (x1 == 0) goto B15;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.RefreshInProcessing(/* … */);
        goto B6;

    B5:
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.RefreshInComplete(/* … */);

    B6:
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, #2
        if (ArmCondition.NE) goto B10;
        Mysekai.MysekaiConvertFixtureSlotCellTimerView.RefreshInProcessing(/* … */);

    B10:
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w9, #2
        if (ArmCondition.NE) goto B14;
        // cmp w8, #0
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView.RefreshInProcessing);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertFurnitureSlotModel slotModel, Action<MysekaiConvertFurnitureSlotModel> onSelected, Action<MysekaiConvertFurnitureSlotModel> onShortenSlot)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.SetupView);

    B2:
        UnresolvedCall();
    }

    public void SetupEffect()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellGaugeView.SetupEffect);

    B2:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        Mysekai.MysekaiConvertFixtureSlotCellGaugeView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        Mysekai.MysekaiConvertFixtureSlotCellTimerView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellButtonView.Setup);

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void UpdateSlotView()
    {
        if (x8 == 0) goto B3;
        // cmp w9, w8
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.RefreshView);

    B3:
        return;

    B4:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureSlotCellView.SetupView);
    }

    public bool get_IsLocked()
    {
        // cmp w8, #0
        return Result();
    }

    public int get_SlotId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
