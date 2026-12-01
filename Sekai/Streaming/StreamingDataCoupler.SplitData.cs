// Sekai.Streaming.StreamingDataCoupler.SplitData
namespace Sekai.Streaming;

class StreamingDataCoupler.SplitData
{
    static SplitData()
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

    public SplitData(SplitInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        CP.Serialize.ExpandableByteBufferCache.RestoreCache(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool Combine(SplitInfo info, ExpandableByteBuffer buffer)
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
        // cmp w8, w9
        if (ArmCondition.NE) goto B15;
        if (x21 == 0) goto B16;
        // cmp w8, w9
        if (ArmCondition.NE) goto B15;
        if (x19 == 0) goto B16;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Append(/* … */);
        if (w8 == 0) goto B18;

    B8:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Append(/* … */);
        // cmp w21, w8
        if (ArmCondition.LO) goto B8;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        Streaming.StreamingCommon.SetSplit(/* … */);
        Streaming.StreamingCommon.SetEncodedLength(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    public void Dispose()
    {
        TailCall(Sekai.Streaming.StreamingDataCoupler.SplitData.Clear);
    }

    public bool SetData(SplitInfo info, byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w22, #1
        if (ArmCondition.GE) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B13;

    B6:
        // cmp w8, w9
        if (ArmCondition.HS) goto B13;
        if (x21 == 0) goto B24;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        // cmp w8, w9
        if (ArmCondition.HS) goto B13;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        // cmp w8, w10
        if (ArmCondition.LS) goto B14;

    B13:
        return Result();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.Serialize.ExpandableByteBufferCache.GetCache(/* … */);
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x23 == 0) goto B24;
        if (x0 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public bool get_Completed()
    {
        // cmp w8, w9
        return Result();
    }

    public ushort get_SplitId()
    {
        return Result();
    }

}
