// Sekai.Extensions.ButtonExtensions
namespace Sekai.Extensions;

class ButtonExtensions
{
    public static void RemoveAllAndAddListener(Button self, Action onClick)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    public static void RemoveAllListeners(Button self)
    {
        if (x0 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B3:
        UnresolvedCall();
    }

}
