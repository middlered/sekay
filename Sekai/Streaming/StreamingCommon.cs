// Sekai.Streaming.StreamingCommon
namespace Sekai.Streaming;

class StreamingCommon
{
    static StreamingCommon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (x9 == 0) goto B10;
        if (x10 == 0) goto B10;
        if (x11 == 0) goto B10;
        UnresolvedCall();
        TailCall(Unresolved);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public static bool CheckHeader(byte[] data, int length, ref bool base64Encode, ref bool split, int offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x21 == 0) goto B51;
        if (w8 == 0) goto B6;
        // cmp w9, w23
        if (ArmCondition.LE) goto B42;
        goto B51;

    B6:
        UnresolvedCall();
        // cmp w9, w23
        if (ArmCondition.GT) goto B51;

    B42:
        // cmp w9, w20
        if (ArmCondition.LS) goto B38;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x9 == 0) goto B39;
        if (w10 == 0) goto B38;
        // cmp w25, w10
        if (ArmCondition.NE) goto B51;
        // cmp w10, w11
        if (ArmCondition.HS) goto B38;
        if (w10 != 0) goto B16;
        UnresolvedCall();
        if (x9 == 0) goto B39;

    B16:
        // tst w10, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        // cmp w25, w10
        if (ArmCondition.NE) goto B51;
        // cmp w10, w11
        if (ArmCondition.HS) goto B38;
        if (w10 != 0) goto B21;
        UnresolvedCall();
        if (x9 == 0) goto B39;

    B21:
        // cmp w10, #2
        if (ArmCondition.LS) goto B38;
        // cmp w25, w10
        if (ArmCondition.NE) goto B51;
        // cmp w10, w11
        if (ArmCondition.HS) goto B38;
        if (w10 != 0) goto B26;
        UnresolvedCall();
        if (x9 == 0) goto B39;

    B26:
        // tst w10, #0xfffffffc
        if (ArmCondition.EQ) goto B38;
        // cmp w25, w9
        if (ArmCondition.NE) goto B51;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B39;
        if (w10 == 0) goto B38;
        // cmp w9, w8
        // cmp w8, w10
        if (ArmCondition.HS) goto B38;
        if (x9 == 0) goto B39;
        if (w10 == 0) goto B38;
        // cmp w8, w9
        return Result();

    B51:
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public static int GetEncodedLength(byte[] data, int offset = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = System.Text.Encoding.UTF8;
        if (w9 == 0) goto B14;

    B2:
        if (x8 != 0) goto B15;
        goto B9;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (w9 != 0) goto B2;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B15:
        if (x0 == 0) goto B9;
        CallIndirect(x10);
        if (x0 == 0) goto B9;
        System.String.TrimStart(/* … */);
        if (w9 == 0) goto B19;
        TailCall(System.Convert.ToInt32);

    B19:
        UnresolvedCall();
        TailCall(System.Convert.ToInt32);

    B9:
        UnresolvedCall();
    }

    public static bool GetSplit(byte[] data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B10;

    B6:
        // cmp w8, w10
        if (ArmCondition.HS) goto B11;
        if (x9 == 0) goto B10;
        if (w10 == 0) goto B11;
        // cmp w8, w9
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private static int InitBaseSequenceNo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        _ = System.DateTime.Second;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Hour;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B6:
        if (w8 == 0) goto B10;

    B7:
        _ = Streaming.StreamingCommon.BaseSequenceNo;
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        goto B7;
    }

    public static byte ParseSignature(byte[] data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        _ = System.Text.Encoding.UTF8;
        if (w9 == 0) goto B15;

    B12:
        if (x0 != 0) goto B16;
        goto B9;

    B14:
        UnresolvedCall();
        _ = System.Text.Encoding.UTF8;
        if (w9 != 0) goto B12;

    B15:
        UnresolvedCall();
        if (x21 == 0) goto B9;

    B16:
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        System.String.TrimStart(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.Byte.TryParse(/* … */);
        // cmp w0, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void SetEncodedLength(byte[] data, int encodedLength)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        System.Int32.ToString(/* … */);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B14;
        // cmp w0, w8
        if (ArmCondition.NE) goto B13;
        _ = System.Text.Encoding.UTF8;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public static void SetSplit(byte[] data, bool split)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w20 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 != 0) goto B12;
        goto B16;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w20 & (1UL << 0)) != 0) goto B3;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B16;

    B12:
        if (w9 == 0) goto B17;
        if (x19 == 0) goto B16;
        // cmp w21, w9
        if (ArmCondition.HS) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public static int get_BaseSequenceNo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B7;

    B3:
        if (w9 == 0) goto B9;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        // cmn w8, #1
        if (ArmCondition.NE) goto B3;

    B7:
        if (w9 == 0) goto B10;
        TailCall(Sekai.Streaming.StreamingCommon.InitBaseSequenceNo);

    B9:
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
        TailCall(Sekai.Streaming.StreamingCommon.InitBaseSequenceNo);
    }

    private static void set_BaseSequenceNo(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

}
