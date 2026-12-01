// Sekai.StreamingLiveEnterWithTicketOrWithoutTicketDialog
namespace Sekai;

class StreamingLiveEnterWithTicketOrWithoutTicketDialog
{
    public StreamingLiveEnterWithTicketOrWithoutTicketDialog()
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
        if (x21 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetStreamingLiveTicketName(/* … */);
        // cmp w20, #0
        if (x21 == 0) goto B14;
        UI.UITextureLoader.Load(/* … */);
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetStreamingLiveTicketName(/* … */);
        if (x20 == 0) goto B14;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B14;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public bool get_IsUseTicket()
    {
        if (x0 == 0) goto B2;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

}
