// Sekai.Streaming.SoundData
namespace Sekai.Streaming;

class SoundData
{
    static SoundData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x8 == 0) goto B10;

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Streaming.Signature.AddSignature(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B10:
        UnresolvedCall();
    }

    public SoundData(CompressType compress = (CompressType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CP.ExpandableFloatBuffer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void Copy(SoundData src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        if (x0 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        if (x0 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B24;
        if (x21 == 0) goto B24;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public override void Init()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Streaming.StreamingCommon.BaseSequenceNo;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B11;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B11;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w22, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B19;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        // cmp w3, #1
        if (ArmCondition.LT) goto B11;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CP.Serialize.SerializableBuffer.CopyTo(/* … */);

    B11:
        return Result();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B19;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        // cmp w3, #1
        if (ArmCondition.LT) goto B11;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        CP.Serialize.SerializableBuffer.CopyTo(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public void SetEncodedData(byte[] bytes, int length, CompressType compress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B14;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        if (x0 == 0) goto B14;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B14;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        return;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length);

    B14:
        UnresolvedCall();
    }

    public void SetSamplingData(float[] samples, int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (w21 == 0) goto B12;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B16;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        if (x0 == 0) goto B16;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B16;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        if (x0 == 0) goto B16;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind);

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length);

    B16:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B23;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B22;
        if (w1 == 0) goto B22;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        CP.Serialize.SerializableBuffer.CopyFrom(/* … */);
        return Result();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B22;
        if (w1 == 0) goto B22;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        CP.Serialize.SerializableBuffer.CopyFrom(/* … */);
        return Result();

    B22:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    public int get_Channels()
    {
        return Result();
    }

    public byte[] get_EncodedData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_EncodedDataLength()
    {
        return Result();
    }

    public int get_SamplingDataLength()
    {
        return Result();
    }

    public float[] get_SamplingDatas()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_SamplingRate()
    {
        return Result();
    }

    public override Signature get_Signature()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void set_Channels(int value)
    {
        return;
    }

    public void set_EncodedDataLength(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length);

    B4:
        UnresolvedCall();
    }

    public void set_SamplingDataLength(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length);

    B4:
        UnresolvedCall();
    }

    public void set_SamplingRate(int value)
    {
        return;
    }

}
