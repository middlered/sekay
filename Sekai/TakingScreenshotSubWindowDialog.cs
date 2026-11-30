// Sekai.TakingScreenshotSubWindowDialog
namespace Sekai;

class TakingScreenshotSubWindowDialog
{
    public TakingScreenshotSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnCancel()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void Setup(Action onCancel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

}
