// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListView
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectListView
{
    public MysekaiConvertFurnitureItemSelectListView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x21 == 0) goto B15;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B15;

    B13:
        Mysekai.MysekaiConvertFurnitureItemSelectListCell.Setup(/* … */);
        return;

    B14:
        CallIndirect(x8);
        if (x20 != 0) goto B13;

    B15:
        UnresolvedCall();
    }

    public void Setup(IList<MysekaiConvertFurnitureItemSelectListCellData> cellDataList, bool resetContentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.MysekaiConvertFurnitureItemSelectListView.SetupScroller(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

    private void SetupScroller(bool resetContentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B15;
        FixedSizeReuseScroller.set_Vertical(/* … */);
        if (x21 == 0) goto B15;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B15;

    B13:
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B14:
        CallIndirect(x8);
        if (x20 != 0) goto B13;

    B15:
        UnresolvedCall();
    }

}
