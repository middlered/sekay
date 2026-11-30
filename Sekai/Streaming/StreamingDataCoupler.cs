// Sekai.Streaming.StreamingDataCoupler
namespace Sekai.Streaming;

class StreamingDataCoupler
{
    public StreamingDataCoupler()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public StreamingDataCoupler.CombineResult Combine(byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        Streaming.SplitInfo.Parse(/* … */);
        if (w0 == 0) goto B13;
        Streaming.StreamingDataCoupler.SetSplitData(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, w9
        if (ArmCondition.NE) goto B14;
        Streaming.StreamingDataCoupler.SplitData.Combine(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Streaming.StreamingCommon.SetSplit(/* … */);
        if (x8 == 0) goto B15;
        Streaming.StreamingCommon.SetEncodedLength(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        Streaming.StreamingDataCoupler.SplitData.Clear(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private StreamingDataCoupler.SplitData SetSplitData(SplitInfo info, byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        CallConstructor<Streaming.StreamingDataCoupler.SplitData>(/* … */);
        if (x22 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B7:
        if (x0 == 0) goto B9;
        Streaming.StreamingDataCoupler.SplitData.SetData(/* … */);
        // cmp w0, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    public override string ToString()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public ExpandableByteBuffer get_CombinedBuffer()
    {
        return Result();
    }

}
