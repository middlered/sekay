// Sekai.Streaming.VirtualLiveMessageData
namespace Sekai.Streaming;

class VirtualLiveMessageData
{
    static VirtualLiveMessageData()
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

    public VirtualLiveMessageData(CompressType compress = (CompressType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.ExpandableByteBuffer>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public VirtualLiveMessageData CopyFrom(GroupMessagePacketData data)
    {
        UnresolvedCall();
        if (x1 == 0) goto B2;
        TailCall(Sekai.Streaming.VirtualLiveMessageData.CopyFrom);

    B2:
        UnresolvedCall();
    }

    public VirtualLiveMessageData CopyFrom(MessagePacketData data)
    {
        UnresolvedCall();
        if (x1 == 0) goto B2;
        TailCall(Sekai.Streaming.VirtualLiveMessageData.CopyFrom);

    B2:
        UnresolvedCall();
    }

    public VirtualLiveMessageData CopyFrom(VirtualLiveMessageData src)
    {
        if (x1 == 0) goto B5;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;
        TailCall(Sekai.Streaming.VirtualLiveMessageData.CopyFrom);

    B5:
        UnresolvedCall();
    }

    public VirtualLiveMessageData CopyFrom(byte[] data)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Streaming.VirtualLiveMessageData.CopyFrom);

    B2:
        UnresolvedCall();
    }

    public VirtualLiveMessageData CopyFrom(byte[] data, int offset, int dataLength)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B6:
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        if (x0 == 0) goto B9;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x0 == 0) goto B9;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.BlockCopy(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void CopyTo(GroupMessagePacketData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w1, #0
        if (ArmCondition.LE) goto B8;
        if (x8 == 0) goto B5;
        // cmp w1, w8
        if (ArmCondition.EQ) goto B6;

    B5:
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyTo);

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void CopyTo(MessagePacketData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w1, #0
        if (ArmCondition.LE) goto B8;
        if (x8 == 0) goto B5;
        // cmp w1, w8
        if (ArmCondition.EQ) goto B6;

    B5:
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B9;
        TailCall(CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyTo);

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public override void Init()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = Streaming.StreamingCommon.BaseSequenceNo;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B10;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B11;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadString(/* … */);
        UnresolvedCall();
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B11;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        CP.Serialize.SerializableBuffer.CopyTo(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B6;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteString(/* … */);
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B6;
        if (x20 == 0) goto B6;
        CP.Serialize.SerializableBuffer.CopyFrom(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public byte[] get_Data()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_DataLength()
    {
        return Result();
    }

    public int get_MessageId()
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

    public string get_UserId()
    {
        return Result();
    }

    public void set_DataLength(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.set_Length(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public void set_MessageId(int value)
    {
        return;
    }

    public void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
