// Sekai.Streaming.StreamingData
namespace Sekai.Streaming;

class StreamingData
{
    public StreamingData(CompressType compress = (CompressType)2)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public virtual void AddTime(long ticks)
    {
        return;
    }

    public void Copy(StreamingData src)
    {
        if (x1 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public bool Deserialize(SerializableValueSet valueSet, SerializableBuffer buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x20 == 0) goto B21;
        CP.Serialize.SerializableValueSet.StartRead(/* … */);
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 == 0) goto B21;
        // cmp w21, w8
        if (ArmCondition.NE) goto B10;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CallIndirect(x9);
        if (w8 == 0) goto B9;
        CP.Serialize.SerializableValueSet.EndRead(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B13:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Debug.LogErrorFormat(/* … */);
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Init()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B8:
        if (w9 == 0) goto B15;

    B9:
        // cmn w8, #1
        if (ArmCondition.EQ) goto B16;

    B10:
        if (w9 == 0) goto B18;
        return;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B14:
        UnresolvedCall();
        if (w9 != 0) goto B9;

    B15:
        UnresolvedCall();
        // cmn w8, #1
        if (ArmCondition.NE) goto B10;

    B16:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        Streaming.StreamingCommon.InitBaseSequenceNo(/* … */);
        return;

    B18:
        UnresolvedCall();
        return;
    }

    System_Object_array* Sekai_Streaming_StreamingData__ReadArray_object_ (CP_Serialize_SerializableValueSet_o* valueSet, System_Object_array** values, const MethodInfo_1CC4B20* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        if (x1 == 0) goto B5;
        // cmp w22, w8
        if (ArmCondition.EQ) goto B8;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();

    B8:
        // cmp w22, #1
        if (ArmCondition.LT) goto B10;
        Streaming.StreamingData.ReadArray<object>(/* … */);

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    int32_t Sekai_Streaming_StreamingData__ReadArray_object_ (CP_Serialize_SerializableValueSet_o* valueSet, System_Collections_Generic_List_T__o** values, const MethodInfo_1CC4BE0* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        if (x8 != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        // cmp w22, #1
        if (ArmCondition.LT) goto B9;
        Streaming.StreamingData.ReadArray<object>(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    void Sekai_Streaming_StreamingData__ReadArray_object_ (CP_Serialize_SerializableValueSet_o* valueSet, System_Collections_Generic_List_T__o* values, int32_t length, const MethodInfo_1CC4D7C* method) // Native signature
    {
        if (x8 == 0) goto B3;
        // cmp w20, #1
        if (ArmCondition.GE) goto B4;
        goto B14;

    B3:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B14;

    B4:
        if (x21 == 0) goto B15;

    B6:
        // cmp w23, w9
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x9 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 != 0) goto B13;
        goto B15;

    B10:
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x24 != 0) goto B13;
        goto B15;

    B12:
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x24 == 0) goto B15;

    B13:
        CallIndirect(x9);
        // cmp w20, w23
        if (ArmCondition.NE) goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    void Sekai_Streaming_StreamingData__ReadArray_object_ (CP_Serialize_SerializableValueSet_o* valueSet, System_Object_array* values, const MethodInfo_1CC4CA8* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B5:
        CallIndirect(x9);
        // cmp x24, x8
        if (ArmCondition.GE) goto B10;

    B6:
        if (x23 != 0) goto B5;
        System.Activator.CreateInstance<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public bool Serialize(SerializableValueSet valueSet, SerializableBuffer buffer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        CP.Serialize.SerializableValueSet.StartWrite(/* … */);
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B7;
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        CallIndirect(x9);
        CP.Serialize.SerializableValueSet.EndWrite(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool WriteArray(SerializableValueSet valueSet, ISerializableArrayElement[] values)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.Streaming.StreamingData.WriteArray);

    B2:
        UnresolvedCall();
    }

    public static bool WriteArray(SerializableValueSet valueSet, ISerializableArrayElement[] values, int length)
    {
        if (x1 == 0) goto B9;
        if (w2 == 0) goto B9;
        if (x19 == 0) goto B14;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B11;

    B5:
        // cmp w22, w8
        if (ArmCondition.HS) goto B13;
        // cmp x8, #0
        if (x8 == 0) goto B12;
        CallIndirect(x10);
        // cmp w21, w22
        if (ArmCondition.NE) goto B5;
        goto B11;

    B9:
        if (x19 == 0) goto B14;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    bool Sekai_Streaming_StreamingData__WriteArray_object_ (CP_Serialize_SerializableValueSet_o* valueSet, System_Collections_Generic_List_T__o* values, const MethodInfo_1CC4EB4* method) // Native signature
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.Streaming.StreamingData.WriteArray<object>);

    B4:
        UnresolvedCall();
    }

    bool Sekai_Streaming_StreamingData__WriteArray_object_ (CP_Serialize_SerializableValueSet_o* valueSet, System_Collections_Generic_List_T__o* values, int32_t length, const MethodInfo_1CC4F0C* method) // Native signature
    {
        if (x8 == 0) goto B3;
        if (x22 != 0) goto B4;
        goto B11;

    B3:
        UnresolvedCall();
        if (x22 == 0) goto B11;

    B4:
        if (w21 == 0) goto B11;
        if (x19 == 0) goto B15;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B13;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x8, #0
        if (x8 == 0) goto B14;
        CallIndirect(x10);
        // cmp w21, w23
        if (ArmCondition.NE) goto B8;
        goto B13;

    B11:
        if (x19 == 0) goto B15;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public CompressType get_CompressType()
    {
        return Result();
    }

    public int get_SequenceNo()
    {
        return Result();
    }

    public long get_TargetTime()
    {
        return Result();
    }

    protected void set_CompressType(CompressType value)
    {
        return;
    }

    public void set_SequenceNo(int value)
    {
        return;
    }

    public void set_TargetTime(long value)
    {
        return;
    }

}
