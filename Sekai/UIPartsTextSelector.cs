// Sekai.UIPartsTextSelector
namespace Sekai;

class UIPartsTextSelector
{
    public UIPartsTextSelector()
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

    private int GetNextCellNumber(int nextNumber)
    {
        // cmp w8, w1
        // cmp w1, #0
        return Result();
    }

    private bool IsShowLine(int currentIndex, int maxIndex, int selectedIndex, bool isSelected)
    {
        // cmp w8, w3
        // tst w4, #1
        // cmp w1, w2
        return Result();
    }

    private void OnClickDeckSelectArrowLeft()
    {
        // cmp w9, w8
        // cmp w8, #0
        UIPartsSelector.UpdateSelector(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void OnClickDeckSelectArrowRight()
    {
        // cmp w10, w9
        // cmp w8, w11
        UIPartsSelector.UpdateSelector(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    private void SetActivePaging()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B8;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        if (x0 != 0) goto B5;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    protected override void SetCell(int selectedNumber)
    {
        TailCall(Sekai.UIPartsTextSelector.SetSelectedCell);
    }

    private void SetSelectedCell(int selectedNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B7;
        // cmp w26, w19
        CallIndirect(x9);
        // cmp w26, w8
        // cmp w21, w25
        UI.UIPartsSelectorCellBase<object>.ShowsLine(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void Setup(int defaultNumber, int viewCellCount, IEnumerable<UIPartsSelectorCell> cellList, bool isActiveArrow = false)
    {
        UIPartsSelector.Setup(/* … */);
        UIPartsTextSelector.SetupCellNumber(/* … */);
        UIPartsTextSelector.SetActivePaging(/* … */);
        if (w20 == 0) goto B2;
        TailCall(Sekai.UIPartsTextSelector.SetupArrow);

    B2:
        return;
    }

    private void SetupArrow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    private void SetupCellNumber()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        UI.UIPartsSelectorCellBase<object>.SetView(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    protected override void SetupCount(int viewCellCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        CP.MathUtility.ClampMax(/* … */);
        return;
    }

    protected override void UpdateViewPage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.MathUtility.ClampMax(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B4:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w20, w8
        if (ArmCondition.GE) goto B7;
        goto B8;

    B7:
        // cmp w20, w8

    B8:
        if (x0 == 0) goto B11;
        UI.UIPartsSelectorCellBase<object>.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B4;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
