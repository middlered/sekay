// Sekai.MysekaiPresetConfirmationDialog
namespace Sekai;

class MysekaiPresetConfirmationDialog
{
    public MysekaiPresetConfirmationDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(Texture2D image, string message, string positiveButtonText)
    {
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

}
