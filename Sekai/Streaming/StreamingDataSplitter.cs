// Sekai.Streaming.StreamingDataSplitter
namespace Sekai.Streaming;

class StreamingDataSplitter
{
    static StreamingDataSplitter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();
    }

    public StreamingDataSplitter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool CanSplit(int dataLength)
    {
        // cmp w8, w1
        return Result();
    }

    public void Setup(int packetSizeMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B8;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    public bool SplitNext()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        // cmp w9, w8
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B20;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B20;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        // cmp w8, w9
        if (x1 == 0) goto B20;
        Streaming.StreamingDataSplitter.Write(/* … */);
        if (w9 == 0) goto B28;
        // cmp w0, w8
        if (ArmCondition.NE) goto B19;

    B11:
        if (x0 == 0) goto B20;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        Streaming.StreamingCommon.SetSplit(/* … */);
        if (x8 == 0) goto B20;
        Streaming.StreamingCommon.SetEncodedLength(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        // cmp w0, w8
        if (ArmCondition.EQ) goto B11;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public bool StartSplit(byte[] data, int dataLength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B6:
        if (w8 == 0) goto B13;

    B7:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B14;

    B8:
        if (w8 == 0) goto B18;

    B9:
        if (x21 != 0) goto B32;
        goto B31;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        // cmn w9, #1
        if (ArmCondition.NE) goto B8;

    B14:
        if (w9 == 0) goto B17;
        if (w8 != 0) goto B9;
        goto B18;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B18:
        UnresolvedCall();
        if (x21 == 0) goto B31;

    B32:
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B24;

    B21:
        if (x21 != 0) goto B25;
        goto B31;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B24:
        UnresolvedCall();
        if (x21 == 0) goto B31;

    B25:
        // fcmp s1, s0
        if (x8 == 0) goto B31;
        // cmp w21, #2
        if (ArmCondition.LO) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:

    B30:
        // cmp w21, #1
        return Result();

    B31:
        UnresolvedCall();
    }

    private int Write(SplitInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B17;
        System.Text.StringBuilder.Clear(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x21 == 0) goto B17;
        System.Text.StringBuilder.AppendFormat(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B17;
        System.Text.StringBuilder.AppendFormat(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B17;
        System.Text.StringBuilder.AppendFormat(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B17;
        System.Text.StringBuilder.AppendFormat(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B17;
        System.Text.StringBuilder.AppendFormat(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        _ = System.Text.Encoding.UTF8;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private static ushort get_NextSplitId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        // cmn w9, #1
        if (ArmCondition.EQ) goto B8;

    B13:
        if (w8 == 0) goto B14;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        // cmn w9, #1
        if (ArmCondition.NE) goto B13;

    B8:
        if (w9 == 0) goto B11;
        if (w8 != 0) goto B5;

    B14:
        UnresolvedCall();
        goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        goto B14;
    }

    public ExpandableByteBuffer get_SplitBuffer()
    {
        return Result();
    }

    public SplitInfo get_SplitInfo()
    {
        return Result();
    }

}
