// Sekai.StreamingLiveEnterWithTicketDialog
namespace Sekai;

class StreamingLiveEnterWithTicketDialog
{
    public StreamingLiveEnterWithTicketDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(int virtualLiveId, int ownTicketCount, int consumeCount = 1, bool isAfterEvent = false)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetStreamingLiveTicketName(/* … */);
        // cmp w20, #0
        if (x21 == 0) goto B13;
        UI.UITextureLoader.Load(/* … */);
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetStreamingLiveTicketName(/* … */);
        if (x20 == 0) goto B13;
        UI.UITextureLoader.Load(/* … */);
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B13;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

}
