// Sekai.Streaming.StageStatus
namespace Sekai.Streaming;

class StageStatus
{
    public StageStatus()
    {
        TailCall(Sekai.Streaming.ISerializableArrayElement..ctor);
    }

    public void AddTime(long ticks)
    {
        return;
    }

    public object Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Streaming.ISerializableArrayElement>(/* … */);
        TailCall(Sekai.Streaming.StageStatus.Copy);
    }

    public StageStatus Copy(StageStatus src)
    {
        if (x1 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsEqualsExcluseTime(StageStatus data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B47;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.NE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.NE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        // cmp x8, x9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.NE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        // cmp x8, x9
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w23
        if (ArmCondition.NE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B45;
        // cmp w8, w9
        goto B46;

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
    }

    public override bool ReadValues(SerializableValueSet valueSet)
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
        if (x20 == 0) goto B36;
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B6;

    B5:

    B6:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B8;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B9;

    B8:

    B9:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B11;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B12;

    B11:

    B12:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B14;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B15;

    B14:

    B15:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B20:
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CP.Serialize.SerializableValueSet.ReadByte(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);

    B21:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B25:
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);

    B26:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B29:
        CP.Serialize.SerializableValueSet.ReadQuaternion(/* … */);

    B30:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B33;

    B32:
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);
        CP.Serialize.SerializableValueSet.ReadSingle(/* … */);

    B33:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B35;
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);

    B35:
        return Result();

    B36:
        UnresolvedCall();
    }

    public void SetMusic(Nullable<int> index, long targetTime, float startTime)
    {
        return;
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B59;
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        goto B13;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B19:
        goto B66;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B28;

    B27:

    B28:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B34:
        goto B38;

    B70:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();

    B38:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B44;

    B43:
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        CP.Serialize.SerializableValueSet.WriteByte(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);

    B44:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B49;

    B48:
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);

    B49:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B53;

    B52:
        CP.Serialize.SerializableValueSet.WriteQuaternion(/* … */);

    B53:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B56;

    B55:
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);
        CP.Serialize.SerializableValueSet.WriteSingle(/* … */);

    B56:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B58;
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);

    B58:
        return Result();

    B59:
        UnresolvedCall();
    }

    public Nullable<int> get_musicSetlistIndex()
    {
        return Result();
    }

    public float get_musicStartTime()
    {
        return Result();
    }

    public long get_musicTargetTime()
    {
        return Result();
    }

    private void set_musicSetlistIndex(Nullable<int> value)
    {
        return;
    }

    private void set_musicStartTime(float value)
    {
        return;
    }

    private void set_musicTargetTime(long value)
    {
        return;
    }

}
