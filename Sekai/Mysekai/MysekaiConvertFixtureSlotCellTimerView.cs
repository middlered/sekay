// Sekai.Mysekai.MysekaiConvertFixtureSlotCellTimerView
namespace Sekai.Mysekai;

class MysekaiConvertFixtureSlotCellTimerView
{
    public MysekaiConvertFixtureSlotCellTimerView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        TailCall(Unresolved);
    }

    private void OnShortenSlot()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void PlayConvertStart(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (x0 == 0) goto B8;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B8:
        UnresolvedCall();
    }

    public void Refresh(MysekaiConvertFurnitureSlotModel slotModel)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellTimerView.RefreshInProcessing);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void RefreshInProcessing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertFurnitureSlotModel slotModel, Action onShortenSlot)
    {
        UnresolvedCall();
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.GT) goto B13;
        if (w8 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        Mysekai.MysekaiConvertFixtureSlotCellTimerView.SetupInReady(/* … */);
        goto B8;

    B13:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #3
        if (ArmCondition.NE) goto B8;
        Mysekai.MysekaiConvertFixtureSlotCellTimerView.SetupInComplete(/* … */);
        goto B8;

    B3:
        Mysekai.MysekaiConvertFixtureSlotCellTimerView.SetupInLocked(/* … */);
        goto B8;

    B5:
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (x0 == 0) goto B9;
        UI.CustomButton.SetActive(/* … */);
        Mysekai.MysekaiConvertFixtureSlotCellTimerView.RefreshInProcessing(/* … */);

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellTimerView.SetupShortenSlotButton);

    B9:
        UnresolvedCall();
    }

    private void SetupInComplete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetupInLocked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetupInProcessing()
    {
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (x0 == 0) goto B2;
        UI.CustomButton.SetActive(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFixtureSlotCellTimerView.RefreshInProcessing);

    B2:
        UnresolvedCall();
    }

    private void SetupInReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.GraphicExtensions.SetOpacity(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B7;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B7:
        UnresolvedCall();
    }

    private void SetupShortenSlotButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B6:
        UnresolvedCall();
    }

    private void ShowShortenLockedBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B9;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B9;
        UI.UIPartsCommonBalloon.Setup(/* … */);
        if (x0 == 0) goto B9;
        UI.UIPartsCommonBalloon.Show(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

}
