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
        if (x20 == 0) goto B27;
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
        if (ArmCondition.LT) goto B27;
        goto B13;

    B10:

    B11:

    B12:
        // cmp x25, x8
        if (ArmCondition.GE) goto B27;

    B13:
        // cmp x25, x8
        if (ArmCondition.HS) goto B28;
        if (x28 == 0) goto B12;
        if (x24 != 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B29;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B25;

    B21:

    B22:
        // cmp x25, x8
        if (ArmCondition.HS) goto B28;
        UnresolvedCall();
        if (x24 != 0) goto B11;
        goto B29;

    B25:
        UnresolvedCall();
        if (x0 != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B27:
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
        if (ArmCondition.LT) goto B29;
        goto B14;

    B11:

    B12:

    B13:
        // cmp x25, x8
        if (ArmCondition.GE) goto B29;

    B14:
        // cmp x25, x8
        if (ArmCondition.HS) goto B30;
        if (x28 == 0) goto B13;
        if (x24 != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B31;
        // cmp w11, w10
        if (ArmCondition.LO) goto B22;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B26;

    B22:

    B23:
        // cmp x25, x8
        if (ArmCondition.HS) goto B30;
        UnresolvedCall();
        if (x24 != 0) goto B12;
        goto B31;

    B26:
        UnresolvedCall();
        if (x0 != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        // cmp w8, #0
        if (ArmCondition.GT) goto B31;

    B29:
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
        if (x20 == 0) goto B13;
        if (x21 == 0) goto B14;
        // cmp w1, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B14;
        Streaming.StageStatus.Copy(/* … */);
        goto B12;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Streaming.StageStatus.Copy(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();

    B12:

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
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
        if (x8 == 0) goto B30;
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
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        if (x10 == 0) goto B30;

    B14:
        if (w9 == 0) goto B31;
        if (x11 == 0) goto B30;
        if (w8 != 0) goto B14;
        goto B9;

    B18:
        // cmp w23, #1
        if (ArmCondition.LT) goto B29;
        goto B21;

    B20:
        // cmp w21, w23
        if (ArmCondition.EQ) goto B29;

    B21:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        if (x10 == 0) goto B30;

    B25:
        if (w9 == 0) goto B31;
        if (x11 == 0) goto B30;
        if (w8 != 0) goto B25;
        goto B20;

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public StatusData Copy(StatusData src)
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
        if (x24 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B6;

    B5:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;

    B6:
        if (x23 == 0) goto B82;
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B82;
        Streaming.StageStatus.Copy(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;
        goto B18;

    B12:
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B82;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Streaming.StageStatus.Copy(/* … */);
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        goto B5;

    B18:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B22;

    B20:
        // cmp w8, #0
        if (ArmCondition.GT) goto B82;

    B21:
        // cmp w22, w8
        if (ArmCondition.GE) goto B49;

    B22:
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B82;
        // cmp w22, w8
        if (ArmCondition.GE) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B28;

    B26:
        if (x28 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if (x23 == 0) goto B82;
        if (x28 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B34;

    B32:

    B33:
        // cmp x26, x8
        if (ArmCondition.GE) goto B21;

    B34:
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;
        if (x27 == 0) goto B33;
        if (x8 != 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B82;
        // cmp w11, w10
        if (ArmCondition.LO) goto B42;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B44;

    B42:
        // cmp w11, w10
        if (ArmCondition.HS) goto B46;

    B43:
        goto B47;

    B44:
        UnresolvedCall();
        if (x0 == 0) goto B83;
        // cmp w11, w10
        if (ArmCondition.LO) goto B43;

    B46:
        // cmp x9, x8

    B47:
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;
        UnresolvedCall();
        goto B33;

    B49:
        // cmp w8, #1
        if (ArmCondition.LT) goto B80;
        goto B53;

    B51:
        // cmp w8, #0
        if (ArmCondition.GT) goto B82;

    B52:
        // cmp w22, w8
        if (ArmCondition.GE) goto B80;

    B53:
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B82;
        // cmp w22, w8
        if (ArmCondition.GE) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B59;

    B57:
        if (x28 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();

    B59:
        if (x23 == 0) goto B82;
        if (x28 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B65;

    B63:

    B64:
        // cmp x26, x8
        if (ArmCondition.GE) goto B52;

    B65:
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;
        if (x27 == 0) goto B64;
        if (x8 != 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B82;
        // cmp w11, w10
        if (ArmCondition.LO) goto B73;
        // cmp x12, x8
        if (ArmCondition.EQ) goto B75;

    B73:
        // cmp w11, w10
        if (ArmCondition.HS) goto B77;

    B74:
        goto B78;

    B75:
        UnresolvedCall();
        if (x0 == 0) goto B83;
        // cmp w11, w10
        if (ArmCondition.LO) goto B74;

    B77:
        // cmp x9, x8

    B78:
        // cmp x26, x8
        if (ArmCondition.HS) goto B81;
        UnresolvedCall();
        goto B64;

    B80:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Streaming.StreamingCommon.BaseSequenceNo;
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
        if (ArmCondition.EQ) goto B45;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B63;
        // cmp w0, w8
        if (ArmCondition.NE) goto B73;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        goto B73;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B73;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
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
        if (ArmCondition.LT) goto B72;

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
        goto B72;

    B45:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        Streaming.StreamingData.ReadArray<object>(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B54;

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

    B54:
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B62;

    B56:
        if (x0 == 0) goto B74;
        // cmp w21, w8
        if (ArmCondition.GE) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B60;

    B59:
        UnresolvedCall();

    B60:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        if (x22 == 0) goto B74;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B56;

    B62:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CP.Serialize.SerializableValueSet.ReadDouble(/* … */);
        CP.Serialize.SerializableValueSet.ReadDouble(/* … */);
        goto B73;

    B63:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;

    B64:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B72;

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

    B72:
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        CP.Serialize.SerializableValueSet.ReadDouble(/* … */);

    B73:
        return Result();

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
        if (x19 == 0) goto B69;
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
        if (ArmCondition.EQ) goto B42;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B57;
        // cmp w0, w8
        if (ArmCondition.NE) goto B67;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        goto B67;

    B23:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        goto B67;

    B25:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;
        goto B67;

    B27:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;

    B28:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B68;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;

    B31:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B69;
        Streaming.StreamingData.WriteArray(/* … */);
        if (w0 == 0) goto B68;
        // cmp w21, w8
        if (ArmCondition.LT) goto B31;

    B35:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;

    B37:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B69;
        Streaming.StreamingData.WriteArray(/* … */);
        if (w0 == 0) goto B68;
        // cmp w21, w8
        if (ArmCondition.LT) goto B37;
        goto B65;

    B42:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B68;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B46:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B69;
        Streaming.StreamingData.WriteArray(/* … */);
        if (w0 == 0) goto B68;
        // cmp w21, w8
        if (ArmCondition.LT) goto B46;

    B50:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;

    B52:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B69;
        Streaming.StreamingData.WriteArray(/* … */);
        if (w0 == 0) goto B68;
        // cmp w21, w8
        if (ArmCondition.LT) goto B52;

    B56:
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        CP.Serialize.SerializableValueSet.WriteDouble(/* … */);
        goto B66;

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;

    B58:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B68;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;

    B61:
        if (x0 == 0) goto B69;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B69;
        Streaming.StreamingData.WriteArray(/* … */);
        if (w0 == 0) goto B68;
        // cmp w21, w8
        if (ArmCondition.LT) goto B61;

    B65:
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);

    B66:
        CP.Serialize.SerializableValueSet.WriteDouble(/* … */);

    B67:

    B68:
        return Result();

    B69:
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
