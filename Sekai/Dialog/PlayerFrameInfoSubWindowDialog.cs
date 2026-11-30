// Sekai.Dialog.PlayerFrameInfoSubWindowDialog
namespace Sekai.Dialog;

class PlayerFrameInfoSubWindowDialog
{
    public PlayerFrameInfoSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void OnClosed()
    {
        DialogBase.OnClosed(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.PlayerFrameCell.Dispose);

    B2:
        UnresolvedCall();
    }

    public void Setup(PlayerFrameModel model)
    {
        if (x1 == 0) goto B5;
        _ = PlayerFrameModel.FrameName;
        if (x21 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        _ = PlayerFrameModel.FrameDescription;
        if (x21 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.PlayerFrameCell.Setup);

    B5:
        UnresolvedCall();
    }

}
