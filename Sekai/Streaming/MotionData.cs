// Sekai.Streaming.MotionData
namespace Sekai.Streaming;

class MotionData
{
    static MotionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Streaming.Signature.AddSignature(/* … */);
        TailCall(Unresolved);
    }

    public MotionData(CompressType compress = (CompressType)2)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public override void AddTime(long ticks)
    {
        if (x8 == 0) goto B20;
        // cmp w10, #1
        if (ArmCondition.LT) goto B20;
        // cmp x9, #4
        if (ArmCondition.HS) goto B4;
        goto B7;

    B4:

    B5:
        if (ArmCondition.NE) goto B5;
        if (x11 == 0) goto B20;

    B7:

    B8:
        if (ArmCondition.NE) goto B8;

    B20:
        if (x9 == 0) goto B24;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.LT) goto B24;

    B22:
        if (x10 == 0) goto B17;
        if (ArmCondition.NE) goto B22;

    B24:
        return;

    B17:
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
        if (x1 == 0) goto B17;
        CP.Serialize.SerializableValueSet.WriteLongArray(/* … */);
        if (x21 == 0) goto B17;
        if (w20 == 0) goto B14;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B15;

    B10:
        // cmp x22, x8
        if (ArmCondition.HS) goto B2;
        // cmp x8, #0
        if (x8 == 0) goto B16;
        CallIndirect(x10);
        // cmp x20, x22
        if (ArmCondition.NE) goto B10;
        goto B15;

    B14:
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);

    B15:

    B16:
        return Result();

    B2:
        UnresolvedCall();

    B17:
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
