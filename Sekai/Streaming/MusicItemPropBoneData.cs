// Sekai.Streaming.MusicItemPropBoneData
namespace Sekai.Streaming;

class MusicItemPropBoneData
{
    public MusicItemPropBoneData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(System.Object..ctor);
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.ReadVector3(/* … */);
        CP.Serialize.SerializableValueSet.ReadUShortVector3(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteVector3(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        CP.Serialize.SerializableValueSet.WriteUShortVector3(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

}
