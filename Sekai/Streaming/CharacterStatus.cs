// Sekai.Streaming.CharacterStatus
namespace Sekai.Streaming;

class CharacterStatus
{
    public CharacterStatus()
    {
        TailCall(Sekai.Streaming.ISerializableArrayElement..ctor);
    }

    public void AddTime(long ticks)
    {
        return;
    }

    public object Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Streaming.ISerializableArrayElement>(/* … */);
        if (x20 == 0) goto B5;
        if (x19 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CharacterStatus Copy(CharacterStatus src)
    {
        if (x1 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool IsEqualsExcluseTime(CharacterStatus data)
    {
        if (x1 == 0) goto B9;
        // cmp w8, w9
        if (ArmCondition.NE) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B8;
        // cmp w8, w9
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool IsEqualsExcluseTimeAndFx(CharacterStatus data)
    {
        if (x1 == 0) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;
        // cmp w8, w9
        return Result();

    B7:
        return Result();

    B8:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B34;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B8;
        // cmp w0, w8
        if (ArmCondition.HI) goto B13;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B22;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        goto B28;

    B8:
        // cmp w0, w8
        if (ArmCondition.HI) goto B17;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B23;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B29;

    B13:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B36;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B29;

    B17:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B27;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B25;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        goto B29;

    B22:
        goto B28;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B29;

    B36:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B37:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        goto B30;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B26:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        goto B31;

    B27:

    B28:
        System.String.op_Equality(/* … */);

    B29:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);

    B30:
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);

    B31:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        return Result();

    B34:
        UnresolvedCall();
    }

    private bool ReadValuesCostume(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool ReadValuesCostumeAndFx(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool ReadValuesCostumeAndVisibleAndFx(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        return Result();

    B2:
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B8;
        // cmp w0, w8
        if (ArmCondition.HI) goto B13;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B22;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        goto B28;

    B8:
        // cmp w0, w8
        if (ArmCondition.HI) goto B17;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B23;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B29;

    B13:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B36;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B29;

    B17:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B27;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B25;
        // cmp w0, w8
        if (ArmCondition.NE) goto B29;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        goto B29;

    B22:
        goto B28;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        goto B29;

    B36:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B37:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        goto B30;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B26:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        goto B31;

    B27:

    B28:
        System.String.op_Equality(/* … */);

    B29:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);

    B30:
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);

    B31:
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        return Result();

    B34:
        UnresolvedCall();
    }

    private bool WriteValuesCostume(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool WriteValuesCostumeAndFx(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool WriteValuesCostumeAndVisibleAndFx(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

}
