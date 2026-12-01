// Sekai.PluginBridge.iOSMailerLaunchPlugin
namespace Sekai.PluginBridge;

class iOSMailerLaunchPlugin
{
    public iOSMailerLaunchPlugin()
    {
        TailCall(System.Object..ctor);
    }

    private static bool LaunchMailer(string toAddress, string subject, string body, byte[] attachmentData, int attachmentLength, string logFileName)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x21, #0
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #0
        return Result();
    }

    public bool LaunchMailer(string toAddress, string subject, string body, byte[] attachmentData, string logFileName)
    {
        if (x4 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #0
        return Result();

    B2:
        UnresolvedCall();
    }

}
