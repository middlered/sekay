// Sekai.iOSMailerLauncher
namespace Sekai;

class iOSMailerLauncher
{
    public iOSMailerLauncher(string attachmentFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<PluginBridge.iOSMailerLaunchPlugin>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Launch(string toAddress, string subject, string body, string attachmentFilePath, Action onSuccess, Action onError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:
        iOSMailerLauncher.ReadAttachmentFile(/* … */);

    B5:
        if (x0 == 0) goto B11;
        PluginBridge.iOSMailerLaunchPlugin.LaunchMailer(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x20 == 0) goto B10;

    B8:
        TailJumpIndirect(x2);

    B9:
        if (x19 != 0) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private byte[] ReadAttachmentFile(string attachmentFilePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.IO.FileStream>(/* … */);
        UnresolvedCall();
        CallConstructor<System.IO.BinaryReader>(/* … */);
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x19 == 0) goto B25;
        CallIndirect(x9);
        if (x21 == 0) goto B12;

    B5:
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);

    B12:
        if (x20 != 0) goto B26;

    B13:
        if (x20 == 0) goto B21;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);

    B21:
        if (x0 != 0) goto B23;
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B29;
        goto B29;

    B29:
        // cmp w21, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B5;
        goto B12;

    B33:
        UnresolvedCall();
        goto B35;

    B35:
        goto B37;

    B37:
        // cmp w21, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
