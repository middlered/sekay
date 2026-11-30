// Sekai.Mysekai.MysekaiGateSendInvitationCompletedDialog
namespace Sekai.Mysekai;

class MysekaiGateSendInvitationCompletedDialog
{
    public MysekaiGateSendInvitationCompletedDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public void Setup(MysekaiGateSendInvitationCompletedViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UI.UITextureLoader.LoadSync(/* … */);
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        UIPartsCircleCharacterSDIcon.Setup(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B7:
        UnresolvedCall();
    }

}
