// Sekai.Streaming.PoseData
namespace Sekai.Streaming;

class PoseData
{
    public PoseData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public PoseData Copy(PoseData src)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B5;
        Streaming.BoneDatas.Copy(/* … */);
        if (x0 == 0) goto B5;
        Streaming.ShapeDatas.Copy(/* … */);
        if (x0 == 0) goto B5;
        Streaming.MusicItemPropBoneDatas.Copy(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public PoseData Copy(PoseDataOld src)
    {
        if (x1 == 0) goto B5;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 == 0) goto B5;
        Streaming.BoneDatas.Copy(/* … */);
        if (x0 == 0) goto B5;
        Streaming.ShapeDatas.Copy(/* … */);
        if (x0 == 0) goto B5;
        Streaming.MusicItemPropBoneDatas.Copy(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        TailCall(Sekai.Streaming.PoseData.ReadValuesCharacter);
    }

    private bool ReadValuesCharacter(SerializableValueSet valueSet)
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
        if (x20 == 0) goto B34;
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);
        CP.Serialize.SerializableValueSet.ReadUShortVector3(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B11:
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);
        CP.Serialize.SerializableValueSet.ReadUShortVector3(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);

    B12:
        if (x0 == 0) goto B34;
        Streaming.BoneDatas.ReadValues(/* … */);
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B34;
        Streaming.ShapeDatas.ReadValues(/* … */);
        if (w0 == 0) goto B33;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B24:
        if (x0 == 0) goto B34;
        Streaming.MusicItemPropBoneDatas.ReadValues(/* … */);
        if (w0 == 0) goto B33;

    B26:
        CP.Serialize.SerializableValueSet.ReadShort(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B31:
        CP.Serialize.SerializableValueSet.ReadBool(/* … */);

    B32:

    B33:
        return Result();

    B34:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        TailCall(Sekai.Streaming.PoseData.WriteValuesCharacter);
    }

    private bool WriteValuesCharacter(SerializableValueSet valueSet)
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
        if (x19 == 0) goto B40;
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        CP.Serialize.SerializableValueSet.WriteUShortVector3(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B11:
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        CP.Serialize.SerializableValueSet.WriteUShortVector3(/* … */);

    B12:
        if (x23 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B39;
        if (x23 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B39;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B32;

    B28:
        if (x22 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        Streaming.StreamingData.WriteArray<object>(/* … */);
        if (w0 == 0) goto B39;

    B32:
        // fcmp s0, s1
        CP.Serialize.SerializableValueSet.WriteShort(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B38;

    B37:
        CP.Serialize.SerializableValueSet.WriteBool(/* … */);

    B38:

    B39:
        return Result();

    B40:
        UnresolvedCall();
    }

    public int get_BoneCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_PropBoneCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_ShapeCount()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
