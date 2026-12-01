// Sekai.Mysekai.MysekaiGateTabListController
namespace Sekai.Mysekai;

class MysekaiGateTabListController
{
    public MysekaiGateTabListController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnSelectedTab(MysekaiGateViewType viewType)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void Setup(MysekaiGateViewType viewType)
    {
        TailCall(Sekai.Mysekai.MysekaiGateTabListController.SetupTab);
    }

    public void Setup(MysekaiGateViewType viewType, Action<MysekaiGateViewType> onChangedViewType)
    {
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiGateTabListController.SetupTab);
    }

    private void SetupTab(MysekaiGateViewType viewType)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.CreateTabListCellViewDataArray(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B8:
        UnresolvedCall();
    }

    private void SetupTabCell(MysekaiGateViewType viewType, int dataIndex, GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B8;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        // cmp w9, w21
        if (ArmCondition.LS) goto B9;
        if (x21 == 0) goto B8;
        // cmp w9, w20
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B8;
        Mysekai.MysekaiGateTabListCell.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public Action<MysekaiGateViewType> get_OnChangedViewType()
    {
        return Result();
    }

    private void set_OnChangedViewType(Action<MysekaiGateViewType> value)
    {
        TailCall(Unresolved);
    }

}
