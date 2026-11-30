// Sekai.PaidStreamingLivePlayConfirmDialog
namespace Sekai;

class PaidStreamingLivePlayConfirmDialog
{
    public PaidStreamingLivePlayConfirmDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(int chapterId, string title)
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B10;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x22 == 0) goto B10;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B10;
        UI.CustomText.SetText(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

}
