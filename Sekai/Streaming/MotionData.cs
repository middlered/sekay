// Sekai.Streaming.MotionData
namespace Sekai.Streaming;

class MotionData
{
    static MotionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Streaming.Signature>(/* … */);
        TailCall(Unresolved);
    }

    public MotionData(CompressType compress = (CompressType)2)
    {
        TailCall(Sekai.Streaming.StreamingData..ctor);
    }

    public override void AddTime(long ticks)
    {
        Streaming.StreamingData.AddTime(/* … */);
        if (x8 == 0) goto B9;
        // cmp x10, #0
        // ccmp w10, #1, #8, ne
        if (ArmCondition.LT) goto B9;
        // cmp x9, #4
        if (ArmCondition.HS) goto B4;
        goto B7;

    B4:

    B5:
        if (ArmCondition.NE) goto B5;
        if (x11 == 0) goto B9;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;

    B9:
        if (x8 == 0) goto B16;
        // cmp x21, #0
        // ccmp w21, #1, #8, ne
        if (ArmCondition.LT) goto B16;

    B12:
        if (x8 == 0) goto B17;
        // cmp w22, w9
        if (ArmCondition.HS) goto B18;
        if (x0 == 0) goto B17;
        Streaming.CharacterData.AddTime(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B12;

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public override void Init()
    {
        TailCall(Sekai.Streaming.StreamingData.Init);
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        CP.Serialize.SerializableValueSet.ReadLongArray(/* … */);
        Streaming.StreamingData.ReadArray<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B2;
        CP.Serialize.SerializableValueSet.WriteLongArray(/* … */);
        TailCall(Sekai.Streaming.StreamingData.WriteArray);

    B2:
        UnresolvedCall();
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

}
