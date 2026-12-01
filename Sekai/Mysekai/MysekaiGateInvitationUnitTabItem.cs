// Sekai.Mysekai.MysekaiGateInvitationUnitTabItem
namespace Sekai.Mysekai;

class MysekaiGateInvitationUnitTabItem
{
    public MysekaiGateInvitationUnitTabItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.GenericTabItem<object>..ctor);
    }

    public override void ApplySelected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.GenericTabItem<object>.ApplySelected(/* … */);
        _ = UI.GenericTabItem<object>.IsSelected;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    protected override void RefreshInternal()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        AtlasImage.set_SpriteName(/* … */);
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

}
