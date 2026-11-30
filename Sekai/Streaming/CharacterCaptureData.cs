// Sekai.Streaming.CharacterCaptureData
namespace Sekai.Streaming;

class CharacterCaptureData
{
    public CharacterCaptureData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Streaming.PoseData>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void AddTime(long ticks)
    {
        return;
    }

    public object Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Streaming.PoseData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        Streaming.PoseData.Copy(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public CharacterCaptureData Copy(CharacterCaptureData src)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Streaming.PoseData.Copy(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public CharacterCaptureData Copy(UdpPoseData src)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        Streaming.PoseData.Copy(/* … */);
        return Result();

    B3:
        UnresolvedCall();
    }

    public override bool ReadValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B3;
        CP.Serialize.SerializableValueSet.ReadInt(/* … */);
        CP.Serialize.SerializableValueSet.ReadLong(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if (x1 == 0) goto B3;
        CP.Serialize.SerializableValueSet.WriteInt(/* … */);
        CP.Serialize.SerializableValueSet.WriteLong(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
