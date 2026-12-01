// Sekai.Streaming.BoneData
namespace Sekai.Streaming;

class BoneData
{
    public BoneData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.Object..ctor);
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.ReadUShortVector3(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x19 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteUShortVector3(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

}
