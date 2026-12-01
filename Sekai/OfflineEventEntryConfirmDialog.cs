// Sekai.OfflineEventEntryConfirmDialog
namespace Sekai;

class OfflineEventEntryConfirmDialog
{
    public OfflineEventEntryConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void SetCopyButtonText(string text)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void SetEnableCopyIdButton(bool enabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickCopyButton(Action action)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void Setup(string entryId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        UnresolvedCall();
    }

}
