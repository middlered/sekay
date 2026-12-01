// Sekai.VirtualLiveHomeRewardSubWindowDialog
namespace Sekai;

class VirtualLiveHomeRewardSubWindowDialog
{
    public VirtualLiveHomeRewardSubWindowDialog()
    {
        TailCall(Sekai.CommonRewardSubWindowDialog..ctor);
    }

    public void Setup(UserResource[] resources, string virtualLiveName, long cheerPoint, bool isStreamingLive = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        // cmp w20, #0
        CommonRewardSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B17;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B5:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (x23 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (w20 == 0) goto B10;
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B16;

    B10:
        UnresolvedCall();
        UITextUtility.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B13:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
