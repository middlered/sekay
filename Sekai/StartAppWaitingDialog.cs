// Sekai.StartAppWaitingDialog
namespace Sekai;

class StartAppWaitingDialog
{
    public StartAppWaitingDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Open()
    {
        return;
    }

    public void SetText(string key)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        TailCall(Sekai.DialogBase.Open);
    }

}
