// Sekai.MaterialExchangeCostSelectDialog
namespace Sekai;

class MaterialExchangeCostSelectDialog
{
    public MaterialExchangeCostSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private MaterialExchangeCostSelectDialogCellViewData[] CreateMaterialExchangeCostSelectDialogCellViewData(MasterMaterialExchangeCost[] costs)
    {
        // Generated implementations: 1, 104 bytes total.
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
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private MaterialExchangeCostSelectDialogCell[] GetCellReference()
    {
        // Generated implementations: 2, 208 bytes total.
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
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    private int GetInitializeSelectedIndex(MasterMaterialExchangeCost selectedCost)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.IReadOnlyListExtensions.IndexOf<__Il2CppFullySharedGenericType>);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimationCallback()
    {
        DialogBase.OnFinishOpenAnimationCallback(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.FixedSizeReuseScroller.SetScrollRectMovementType);

    B2:
        UnresolvedCall();
    }

    private void OnSelectCell(int itemIndex, int dataIndex)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B20;
        if (x21 == 0) goto B7;

    B2:
        if (w8 == 0) goto B21;

    B19:
        if (x22 == 0) goto B9;

    B4:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B12;
        goto B16;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B2;

    B7:
        MaterialExchangeCostSelectDialog.GetCellReference(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;

    B12:
        // cmp w9, w20
        if (ArmCondition.LS) goto B17;
        if (x0 == 0) goto B16;
        MaterialExchangeCostSelectDialogCell.Select(/* … */);
        if (x0 == 0) goto B16;
        // cmn w8, #1
        TailCall(UnityEngine.Behaviour.set_enabled);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public void SetScrollPosition(Vector2 scrollPosition)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.FixedSizeReuseScroller.SetScrollPosition);

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterMaterialExchangeCost[] costs, MasterMaterialExchangeCost selectedCost, bool resetContentPosition, Action<MasterMaterialExchangeCost, Vector2> onDecideCost, Action<MasterMaterialExchangeCost, Vector2> onCancelSelect)
    {
        // Generated implementations: 2, 284 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MaterialExchangeCostSelectDialog.CreateMaterialExchangeCostSelectDialogCellViewData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MaterialExchangeCostSelectDialog.GetInitializeSelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x0 == 0) goto B14;
        FixedSizeReuseScroller.SetScrollRectMovementType(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        // cmn w8, #1
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
    }

    private void UpdateDecideButtonState()
    {
        if (x0 == 0) goto B5;
        // cmn w8, #1
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void UpdateItem(int dataIndex, int itemIndex, GameObject cellObject)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        // cmp w9, w21
        if (ArmCondition.LS) goto B18;
        if (x20 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B17;
        MaterialExchangeCostSelectDialogCell.Setup(/* … */);
        // cmn w8, #1
        if (ArmCondition.EQ) goto B16;
        if (x9 == 0) goto B17;
        // cmp w8, w10
        if (ArmCondition.HS) goto B18;
        if (x21 == 0) goto B17;
        if (x19 == 0) goto B16;
        if (x21 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.NE) goto B16;
        MaterialExchangeCostSelectDialogCell.Select(/* … */);
        return;

    B16:
        MaterialExchangeCostSelectDialogCell.Deselect(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

}
