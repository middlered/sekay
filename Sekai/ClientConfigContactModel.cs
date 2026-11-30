// Sekai.ClientConfigContactModel
namespace Sekai;

class ClientConfigContactModel
{
    public ClientConfigContactModel()
    {
        TailCall(System.Object..ctor);
    }

    public string GetContactFormDestinationAddress(SupportContactForm.Type contactFormType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #3
        if (ArmCondition.HS) goto B4;
        _ = ClientConfig.Contact.SupportFormAddress;
        goto B9;

    B4:
        if (ArmCondition.EQ) goto B7;
        // cmp w19, #4
        if (ArmCondition.NE) goto B10;
        _ = ClientConfig.Contact.SupportMessageFormAddress;
        goto B8;

    B7:
        _ = ClientConfig.Contact.SupportInheritFormAddress;

    B8:

    B9:
        // cmp x0, #0
        return Result();

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B12:
        if (w8 == 0) goto B20;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

}
