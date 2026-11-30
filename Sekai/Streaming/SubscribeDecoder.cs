// Sekai.Streaming.SubscribeDecoder
namespace Sekai.Streaming;

class SubscribeDecoder
{
    public SubscribeDecoder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<CP.Serialize.SerializableValueSet>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.MotionData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.MotionCaptureData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.SoundData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.StatusData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.VirtualLiveMessageData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.ComplementInfoData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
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
        UnresolvedCall();
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Streaming.Signature.op_Implicit(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        Streaming.Signature.op_Implicit(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        Streaming.Signature.op_Implicit(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        Streaming.Signature.op_Implicit(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        Streaming.Signature.op_Implicit(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        Streaming.Signature.op_Implicit(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<HCADecoder>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B28;

    B24:
        if (w8 == 0) goto B29;

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B30;

    B26:
        return;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B28:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B30:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();
    }

    public StreamingData Decode(byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Streaming.StreamingCommon.CheckHeader(/* … */);
        if (w0 == 0) goto B42;
        if (w8 == 0) goto B7;
        Streaming.SubscribeDecoder.DecodeSplit(/* … */);
        goto B42;

    B7:
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B9:
        // cmp w22, #1
        if (ArmCondition.LT) goto B34;
        _ = System.Text.Encoding.UTF8;
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;
        CP.Base64Utility.Decode(/* … */);
        if (x0 == 0) goto B34;
        goto B17;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        if (x20 == 0) goto B36;

    B17:
        // cmp w21, w8
        if (ArmCondition.HS) goto B37;
        if (w8 == 0) goto B41;
        Streaming.Signature.IsValid(/* … */);
        if (w0 == 0) goto B42;
        goto B27;

    B41:
        UnresolvedCall();
        Streaming.Signature.IsValid(/* … */);
        if (w0 == 0) goto B42;

    B27:
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B34;
        Streaming.SubscribeDecoder.Deserialize(/* … */);
        if (w0 == 0) goto B34;
        if (x1 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;
        // cmp x1, x8
        if (ArmCondition.NE) goto B42;
        Streaming.SubscribeDecoder.DecodeHCA(/* … */);
        // cmp w0, #0
        goto B42;

    B34:

    B42:
        return Result();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    private bool DecodeHCA(SoundData sound)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x21 == 0) goto B5;

    B2:
        if (x19 != 0) goto B15;
        goto B14;

    B4:
        UnresolvedCall();
        if (x21 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<HCADecoder>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B14;

    B15:
        _ = Streaming.SoundData.EncodedData;
        if (x21 == 0) goto B14;
        HCADecoder.Decode(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B14;
        Streaming.SoundData.SetSamplingData(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private StreamingData DecodeSplit(byte[] data, int length)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        Streaming.StreamingDataCoupler.Combine(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        TailCall(Sekai.Streaming.SubscribeDecoder.Decode);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool Deserialize(byte[] src, int srcOffset, int length, StreamingData dst)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B27;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CP.Serialize.SerializableBufferCache.GetCacheHolder(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.Serialize.SerializableBufferCache.op_Implicit(/* … */);
        if (x0 == 0) goto B29;
        CP.Serialize.SerializableBuffer.CopyFrom(/* … */);
        if (x0 == 0) goto B30;
        CP.Serialize.SerializableBuffer.Rewind(/* … */);
        CP.Serialize.SerializableBuffer.ReadByte(/* … */);
        CallIndirect(x9);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        Streaming.Signature.op_Implicit(/* … */);
        // cmp w22, w0
        if (ArmCondition.NE) goto B24;
        CP.Serialize.SerializableBuffer.ReadInt(/* … */);
        if (w0 != 0) goto B22;
        CP.Serialize.SerializableBuffer.ReadInt(/* … */);
        // cmp w0, #0
        if (ArmCondition.LE) goto B24;
        CP.Serialize.SerializableBuffer.Decompress(/* … */);
        if (x0 == 0) goto B32;
        CP.Serialize.SerializableBuffer.Rewind(/* … */);

    B22:
        if (x0 == 0) goto B31;
        UnresolvedCall();
        Streaming.StreamingData.Deserialize(/* … */);
        // cmp w0, #0
        goto B25;

    B24:

    B25:
        CP.CacheHolder<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        // cmp w19, #3
        return Result();

    B27:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B33;

    B30:
        UnresolvedCall();
        goto B33;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        CP.CacheHolder<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
