// Sekai.Mysekai.DebugModelRoomGateSelectDialog
namespace Sekai.Mysekai;

class DebugModelRoomGateSelectDialog
{
    public DebugModelRoomGateSelectDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Init(Action<MysekaiGateModel> onClickOK)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateUnitListCellViewDataArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        Common1ButtonDialog.OnClickOK(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected override void OnCloseExternal()
    {
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    private void OnSelectedGate(int gateId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiGateUtility.CreateMysekaiGateModel(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiGateUtility.CreateUnitListCellViewDataArray(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B7:
        UnresolvedCall();
    }

    private void SetupListView(MysekaiGateUnitListCell.ViewData[] unitListCellViewDataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateListViewBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Setup);

    B4:
        UnresolvedCall();
    }

}
