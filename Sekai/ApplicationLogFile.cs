// Sekai.ApplicationLogFile
namespace Sekai;

class ApplicationLogFile
{
    public ApplicationLogFile(string logFilePath)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public IEnumerable<byte[]> ReadAsc()
    {
        // Generated implementations: 10, 2228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = System.Environment.CurrentManagedThreadId;
        UnresolvedCall();
        return Result();
    }

    public IEnumerable<byte[]> ReadDesc()
    {
        // Generated implementations: 10, 2468 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ApplicationLogFile.<ReadDesc>d__3>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Write(byte[] data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.IO.FileStream>(/* … */);
        if (x21 == 0) goto B26;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.IO.BinaryWriter>(/* … */);
        if (x19 == 0) goto B28;
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x20 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);

    B15:
        if (x19 != 0) goto B31;

    B16:
        if (x19 == 0) goto B24;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);

    B24:
        if (x0 != 0) goto B27;
        return;

    B26:
        UnresolvedCall();
        goto B32;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B32;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:
        goto B42;
        goto B42;
        goto B36;
        goto B36;

    B36:
        // cmp w20, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B8;
        goto B15;

    B40:
        UnresolvedCall();
        goto B43;
        goto B42;

    B42:

    B43:
        // cmp w20, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        goto B16;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
