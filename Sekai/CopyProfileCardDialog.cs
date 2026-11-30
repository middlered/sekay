// Sekai.CopyProfileCardDialog
namespace Sekai;

class CopyProfileCardDialog
{
    public CopyProfileCardDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void OnFinishCloseAnimationCallback()
    {
        if (x0 == 0) goto B2;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B2:
        UnresolvedCall();
    }

    public void Setup(Texture texture)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

}
