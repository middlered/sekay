// Sekai.PluginBridge.MailerLauncher
namespace Sekai.PluginBridge;

class MailerLauncher
{
    public MailerLauncher(IMailerLauncher _mailerLauncher)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Launch(string toAddress, string subject, string body, string attachmentFilePath, Action onSuccess, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x25 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        TailJumpIndirect(x8);

    B10:
        UnresolvedCall();
    }

}
