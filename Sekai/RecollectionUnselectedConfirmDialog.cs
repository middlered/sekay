// Sekai.RecollectionUnselectedConfirmDialog
namespace Sekai;

class RecollectionUnselectedConfirmDialog
{
    public RecollectionUnselectedConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void ChangeSubText(string key)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

}
