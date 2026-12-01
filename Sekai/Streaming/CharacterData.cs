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
        if (x1 == 0) goto B16;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        if (x21 == 0) goto B16;
        if (w20 == 0) goto B13;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B14;

    B9:
        // cmp x22, x8
        if (ArmCondition.HS) goto B3;
        // cmp x8, #0
        if (x8 == 0) goto B15;
        CallIndirect(x10);
        // cmp x20, x22
        if (ArmCondition.NE) goto B9;
        goto B14;

    B13:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B14:

    B15:
        return Result();

    B3:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

}
