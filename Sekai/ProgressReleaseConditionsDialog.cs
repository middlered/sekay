// Sekai.ProgressReleaseConditionsDialog
namespace Sekai;

class ProgressReleaseConditionsDialog
{
    public ProgressReleaseConditionsDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(string conditions, int progressNow, int progressMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

}
