// Sekai.Streaming.StatusData
namespace Sekai.Streaming;

class StatusData
{
    static StatusData()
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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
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

    public StatusData(CompressType compress = (CompressType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public void AddCharacterStatus(CharacterStatus[] src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B41;
        if (x22 == 0) goto B29;
        // cmp w1, w8
        if (ArmCondition.GE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B7;

    B6:
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        goto B34;

    B32:
        Streaming.CharacterStatus.Copy(/* … */);
        if (x0 == 0) goto B29;

    B11:

    B33:
        // cmp x24, x8
        if (ArmCondition.GE) goto B41;

    B34:
        // cmp x24, x8
        if (ArmCondition.HS) goto B28;
        if (x1 == 0) goto B33;
        if (x0 != 0) goto B32;
        Streaming.CharacterStatus.Clone(/* … */);
        if (x0 == 0) goto B39;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;

    B21:

    B39:
        // cmp x24, x8
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();
        if (x23 != 0) goto B11;
        goto B29;

    B25:
        UnresolvedCall();
        if (x0 != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();

    B41:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public void AddReservedCharacter(CharacterStatus[] src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B31;
        // cmp w1, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B7;

    B5:
        if (x20 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B31;
        if (x20 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        goto B36;

    B34:
        Streaming.CharacterStatus.Copy(/* … */);
        if (x0 == 0) goto B31;

    B12:

    B35:
        // cmp x24, x8
        if (ArmCondition.GE) goto B43;

    B36:
        // cmp x24, x8
        if (ArmCondition.HS) goto B30;
        if (x1 == 0) goto B35;
        if (x0 != 0) goto B34;
        Streaming.CharacterStatus.Clone(/* … */);
        if (x0 == 0) goto B41;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B26;

    B22:

    B41:
        // cmp x24, x8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x23 != 0) goto B12;
        goto B31;

    B26:
        UnresolvedCall();
        if (x0 != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        // cmp w8, #0
        if (ArmCondition.GT) goto B31;

    B43:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public void AddStageStatus(StageStatus src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B24;
        if (x21 == 0) goto B14;
        // cmp w1, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        Streaming.StageStatus.Copy(/* … */);
        goto B23;

    B19:
        Streaming.StageStatus.Clone(/* … */);
        if (x0 == 0) goto B21;
        // cmp w11, w10
        if (ArmCondition.HS) goto B22;

    B21:
        goto B11;

    B22:
        // cmp x9, x8

    B11:
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B14;

    B24:
        return;

    B14:
        UnresolvedCall();
    }

    public override void AddTime(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B30;
        Streaming.StageStatus.AddTime(/* … */);
        // cmp w22, w21
        if (ArmCondition.NE) goto B4;

    B7:
        // cmp w23, #1
        if (ArmCondition.LT) goto B18;
        goto B10;

    B9:
        // cmp w21, w23
        if (ArmCondition.EQ) goto B18;

    B10:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w24, #1
        if (ArmCondition.LT) goto B9;
        if (x25 == 0) goto B30;

    B38:
        // cmp w26, w8
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B30;
        Streaming.CharacterStatus.AddTime(/* … */);
        // cmp w24, w26
        if (ArmCondition.NE) goto B38;
        goto B9;

    B18:
        // cmp w23, #1
        if (ArmCondition.LT) goto B46;
        goto B21;

    B20:
        // cmp w21, w23
        if (ArmCondition.EQ) goto B46;

    B21:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w24, #1
        if (ArmCondition.LT) goto B20;
        if (x25 == 0) goto B30;

    B43:
        // cmp w26, w8
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B30;
        Streaming.CharacterStatus.AddTime(/* … */);
        // cmp w24, w26
        if (ArmCondition.NE) goto B43;
        goto B20;

    B46:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public StatusData Copy(StatusData src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B98:
        if (x20 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B99;
        goto B90;

    B88:

    B89:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GE) goto B99;

    B90:
        if (x22 == 0) goto B82;
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B82;
        Streaming.StageStatus.Copy(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B90;
        goto B99;

    B12:
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B82;
        Streaming.StageStatus.Clone(/* … */);
        if (x0 == 0) goto B88;
        // cmp w11, w10
        if (ArmCondition.LO) goto B88;
        // cmp x9, x8
        goto B89;

    B99:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B22;

    B20:
        // cmp w8, #0
        if (ArmCondition.GT) goto B82;

    B100:
        // cmp w21, w8
        if (ArmCondition.GE) goto B49;

    B22:
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B82;
        // cmp w21, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B104;

    B26:
        if (x28 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();

    B104:
        if (x22 == 0) goto B82;
        if (x28 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B100;
        goto B34;

    B105:
        Streaming.CharacterStatus.Copy(/* … */);

    B33:
        // cmp x26, x8
        if (ArmCondition.GE) goto B100;

    B34:
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;
        if (x1 == 0) goto B33;
        if (x0 != 0) goto B105;
        Streaming.CharacterStatus.Clone(/* … */);
        if (x0 == 0) goto B110;
        // cmp w11, w10
        if (ArmCondition.LO) goto B42;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B44;

    B42:
        // cmp w11, w10
        if (ArmCondition.HS) goto B113;

    B110:
        // cmp x26, x8
        if (ArmCondition.LO) goto B48;
        goto B81;

    B44:
        UnresolvedCall();
        if (x0 == 0) goto B83;
        // cmp w11, w10
        if (ArmCondition.LO) goto B110;

    B113:
        // cmp x9, x8
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;

    B48:
        UnresolvedCall();
        goto B33;

    B49:
        // cmp w8, #1
        if (ArmCondition.LT) goto B97;
        goto B53;

    B51:
        // cmp w8, #0
        if (ArmCondition.GT) goto B82;

    B114:
        // cmp w21, w8
        if (ArmCondition.GE) goto B97;

    B53:
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B82;
        // cmp w21, w8
        if (ArmCondition.GE) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B118;

    B57:
        if (x28 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();

    B118:
        if (x22 == 0) goto B82;
        if (x28 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B114;
        goto B65;

    B119:
        Streaming.CharacterStatus.Copy(/* … */);

    B64:
        // cmp x26, x8
        if (ArmCondition.GE) goto B114;

    B65:
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;
        if (x1 == 0) goto B64;
        if (x0 != 0) goto B119;
        Streaming.CharacterStatus.Clone(/* … */);
        if (x0 == 0) goto B124;
        // cmp w11, w10
        if (ArmCondition.LO) goto B73;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B75;

    B73:
        // cmp w11, w10
        if (ArmCondition.HS) goto B127;

    B124:
        // cmp x26, x8
        if (ArmCondition.LO) goto B79;
        goto B81;

    B75:
        UnresolvedCall();
        if (x0 == 0) goto B83;
        // cmp w11, w10
        if (ArmCondition.LO) goto B124;

    B127:
        // cmp x9, x8
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;

    B79:
        UnresolvedCall();
        goto B64;

    B97:
        return Result();

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Init()
    {
        Streaming.StreamingData.Init(/* … */);
        return;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B74;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B9;
        // cmp w0, w8
        if (ArmCondition.HI) goto B14;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B23;
        // cmp w0, w8
        if (ArmCondition.NE) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B73;

    B9:
        // cmp w0, w8
        if (ArmCondition.HI) goto B18;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B25;
        // cmp w0, w8
        if (ArmCondition.NE) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B73;

    B14:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B27;
        // cmp w0, w8
        if (ArmCondition.NE) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B73;

    B18:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B63;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B45;
        // cmp w0, w8
        if (ArmCondition.NE) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        goto B73;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B73;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        goto B73;

    B27:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;

    B28:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B36;

    B30:
        if (x0 == 0) goto B74;
        // cmp w21, w8
        if (ArmCondition.GE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B34;

    B33:
        UnresolvedCall();

    B34:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        if (x22 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B30;

    B36:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B75;

    B38:
        if (x0 == 0) goto B74;
        // cmp w21, w8
        if (ArmCondition.GE) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B42;

    B41:
        UnresolvedCall();

    B42:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        if (x22 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B38;
        goto B75;

    B45:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;

    B46:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B75;

    B48:
        if (x0 == 0) goto B74;
        // cmp w21, w8
        if (ArmCondition.GE) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        if (x22 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B48;

    B75:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);

    B76:
        CP.Serialize.SerializableValueSet.ReadDouble(/* … */);

    B73:
        return Result();

    B63:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        Streaming.StreamingData.ReadArray<object>(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B77;

    B66:
        if (x0 == 0) goto B74;
        // cmp w21, w8
        if (ArmCondition.GE) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B70;

    B69:
        UnresolvedCall();

    B70:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        if (x22 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B66;

    B77:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B85;

    B79:
        if (x0 == 0) goto B74;
        // cmp w21, w8
        if (ArmCondition.GE) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B83;

    B82:
        UnresolvedCall();

    B83:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        if (x22 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B79;

    B85:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CP.Serialize.SerializableValueSet.ReadDouble(/* … */);
        goto B76;

    B74:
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B129;
        <PrivateImplementationDetails>.ComputeStringHash(/* … */);
        // cmp w0, w8
        if (ArmCondition.HI) goto B9;
        // cmp w0, w8
        if (ArmCondition.HI) goto B14;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B23;
        // cmp w0, w8
        if (ArmCondition.NE) goto B67;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B67;

    B9:
        // cmp w0, w8
        if (ArmCondition.HI) goto B18;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B25;
        // cmp w0, w8
        if (ArmCondition.NE) goto B67;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B67;

    B14:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B27;
        // cmp w0, w8
        if (ArmCondition.NE) goto B67;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B67;

    B18:
        // cmp w0, w8
        if (ArmCondition.EQ) goto B57;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B42;
        // cmp w0, w8
        if (ArmCondition.NE) goto B67;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        goto B67;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B67;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        goto B67;

    B27:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;

    B28:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B104;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;
        goto B74;

    B72:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B73:
        // cmp w21, w8
        if (ArmCondition.GE) goto B91;

    B74:
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B129;
        if (w22 == 0) goto B72;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B73;

    B78:
        // cmp x25, x8
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B104;
        CallIndirect(x9);
        // cmp x22, x25
        if (ArmCondition.NE) goto B78;
        goto B73;

    B42:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;

    B43:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B104;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        goto B84;

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B104;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B116;
        goto B107;

    B82:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B83:
        // cmp w21, w8
        if (ArmCondition.GE) goto B65;

    B84:
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B129;
        if (w22 == 0) goto B82;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B83;

    B88:
        // cmp x25, x8
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B104;
        CallIndirect(x9);
        // cmp x22, x25
        if (ArmCondition.NE) goto B88;
        goto B83;

    B91:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        goto B95;

    B93:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B94:
        // cmp w21, w8
        if (ArmCondition.GE) goto B65;

    B95:
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B129;
        if (w22 == 0) goto B93;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B94;

    B100:
        // cmp x25, x8
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B104;
        CallIndirect(x9);
        // cmp x22, x25
        if (ArmCondition.NE) goto B100;
        goto B94;

    B65:
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);

    B66:
        CP.Serialize.SerializableValueSet.WriteDouble(/* … */);

    B67:

    B104:
        return Result();

    B105:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B106:
        // cmp w21, w8
        if (ArmCondition.GE) goto B116;

    B107:
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B129;
        if (w22 == 0) goto B105;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B106;

    B112:
        // cmp x25, x8
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B104;
        CallIndirect(x9);
        // cmp x22, x25
        if (ArmCondition.NE) goto B112;
        goto B106;

    B116:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;
        goto B120;

    B118:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B119:
        // cmp w21, w8
        if (ArmCondition.GE) goto B56;

    B120:
        if (x0 == 0) goto B129;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B129;
        if (w22 == 0) goto B118;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B119;

    B125:
        // cmp x25, x8
        if (ArmCondition.HS) goto B69;
        if (x0 == 0) goto B104;
        CallIndirect(x9);
        // cmp x22, x25
        if (ArmCondition.NE) goto B125;
        goto B119;

    B56:
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        CP.Serialize.SerializableValueSet.WriteDouble(/* … */);
        goto B66;

    B69:
        UnresolvedCall();

    B129:
        UnresolvedCall();
    }

    public int get_CharacterStatusLength()
    {
        return Result();
    }

    public List<CharacterStatus[]> get_CharacterStatusList()
    {
        return Result();
    }

    public long get_FistTimeStamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_ReservedCharacterLength()
    {
        return Result();
    }

    public List<CharacterStatus[]> get_ReservedCharacterList()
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

    public int get_StageStatusLength()
    {
        return Result();
    }

    public List<StageStatus> get_StageStatusList()
    {
        return Result();
    }

    public void set_CharacterStatusLength(int value)
    {
        return;
    }

    public void set_ReservedCharacterLength(int value)
    {
        return;
    }

    public void set_StageStatusLength(int value)
    {
        return;
    }

}
