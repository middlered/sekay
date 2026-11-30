// Sekai.Streaming.CharacterData
namespace Sekai.Streaming;

class CharacterData
{
    public CharacterData()
    {
        TailCall(System.Object..ctor);
    }

    public void AddTime(long ticks)
    {
        return;
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        Streaming.StreamingData.ReadArray<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B3;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        if (x1 == 0) goto B3;
        TailCall(Sekai.Streaming.StreamingData.WriteArray);

    B3:
        UnresolvedCall();
    }

}
