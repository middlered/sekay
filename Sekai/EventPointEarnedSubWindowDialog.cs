// Sekai.EventPointEarnedSubWindowDialog
namespace Sekai;

class EventPointEarnedSubWindowDialog
{
    public EventPointEarnedSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(int eventPoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B6:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.GetFormat(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

}
