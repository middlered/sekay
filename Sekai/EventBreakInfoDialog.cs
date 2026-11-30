// Sekai.EventBreakInfoDialog
namespace Sekai;

class EventBreakInfoDialog
{
    public EventBreakInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B8;

    B6:
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

}
