// Sekai.ScreenLayerSupportContactTitleModel
namespace Sekai;

class ScreenLayerSupportContactTitleModel
{
    public ScreenLayerSupportContactTitleModel(SupportContactForm.Type contactFormType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<ClientConfigContactModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        ClientConfigContactModel.GetContactFormDestinationAddress(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private string GetDestinationAddress()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ClientConfigContactModel.GetContactFormDestinationAddress);

    B5:
        UnresolvedCall();
    }

    public SupportContactForm.Type get_CurrentContactFormType()
    {
        return Result();
    }

    public string get_ToAddress()
    {
        return Result();
    }

    public void set_ToAddress(string value)
    {
        TailCall(Unresolved);
    }

}
