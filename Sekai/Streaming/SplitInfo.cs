// Sekai.Streaming.SplitInfo
namespace Sekai.Streaming;

class SplitInfo
{
    static SplitInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SplitInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public bool Parse(byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w8, w21
        if (ArmCondition.LE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.GT) goto B3;

    B6:
        if (w8 == 0) goto B9;
        Streaming.StreamingCommon.GetSplit(/* … */);
        if (w0 != 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        Streaming.StreamingCommon.GetSplit(/* … */);
        if (w0 == 0) goto B8;

    B10:
        if (x2 == 0) goto B26;
        System.Buffer.BlockCopy(/* … */);
        if (x8 == 0) goto B26;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.UInt16.TryParse(/* … */);
        if (w0 == 0) goto B8;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.UInt16.TryParse(/* … */);
        if (w0 == 0) goto B8;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.UInt16.TryParse(/* … */);
        if (w0 == 0) goto B8;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.UInt32.TryParse(/* … */);
        if (w0 == 0) goto B8;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        System.UInt32.TryParse(/* … */);
        if (w0 == 0) goto B8;
        if (w8 == 0) goto B25;
        // cmp w9, w8
        if (ArmCondition.HS) goto B25;
        // cmp w8, w9
        return Result();

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B5:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B17:
        // cmp w8, #4
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

}
