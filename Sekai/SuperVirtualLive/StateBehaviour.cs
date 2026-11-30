// Sekai.SuperVirtualLive.StateBehaviour
namespace Sekai.SuperVirtualLive;

class StateBehaviour
{
    public StateBehaviour()
    {
        // Generated implementations: 2, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B7;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B8;

    B2:
        if (x20 == 0) goto B9;

    B3:
        if (x19 == 0) goto B12;

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x20 != 0) goto B17;
        goto B14;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x20 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B17:
        TailCall(Unresolved);
    }

    public Action get_Initialize()
    {
        return Result();
    }

    public Action get_Update()
    {
        return Result();
    }

    public void set_Initialize(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_Update(Action value)
    {
        TailCall(Unresolved);
    }

}
