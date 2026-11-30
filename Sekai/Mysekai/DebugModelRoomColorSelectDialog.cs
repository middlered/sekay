// Sekai.Mysekai.DebugModelRoomColorSelectDialog
namespace Sekai.Mysekai;

class DebugModelRoomColorSelectDialog
{
    public DebugModelRoomColorSelectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common1ButtonDialog.OnClickOK(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x8);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnCloseExternal()
    {
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    private void SelectCell(int index)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B2;

    B2:
        return;
    }

    public void Setup(List<FixtureColorData> colorDatas, Action<int> onClickOK)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.UpdateData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

}
