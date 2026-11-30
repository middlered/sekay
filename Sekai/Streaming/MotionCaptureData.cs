// Sekai.Streaming.MotionCaptureData
namespace Sekai.Streaming;

class MotionCaptureData
{
    static MotionCaptureData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        _ = Streaming.Signature.Next;
        UnresolvedCall();
        CallConstructor<Streaming.Signature>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public MotionCaptureData(CompressType compress = (CompressType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Streaming.StreamingData..ctor);
    }

    public MotionCaptureData Add(UdpPoseData src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B8;
        // cmp w1, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<Streaming.CharacterCaptureData>(/* … */);
        UnresolvedCall();

    B6:
        if (x23 == 0) goto B8;
        Streaming.CharacterCaptureData.Copy(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public MotionCaptureData Add(int characterId, PoseData src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B9;
        // cmp w1, w8
        if (ArmCondition.GE) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<Streaming.CharacterCaptureData>(/* … */);
        UnresolvedCall();

    B6:
        if (x23 == 0) goto B9;
        if (x0 == 0) goto B9;
        Streaming.PoseData.Copy(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public override void AddTime(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Streaming.StreamingData.AddTime(/* … */);
        // cmp w22, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        Streaming.CharacterCaptureData.AddTime(/* … */);
        // cmp w22, w21
        if (ArmCondition.NE) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public MotionCaptureData Copy(MotionCaptureData src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Streaming.StreamingData.Copy(/* … */);
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B5:
        if (x24 == 0) goto B15;
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        UnresolvedCall();
        CallConstructor<Streaming.CharacterCaptureData>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B15;
        Streaming.CharacterCaptureData.Copy(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B14:
        return Result();

    B15:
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

    B2:
        Streaming.StreamingData.ReadArray<object>(/* … */);
        return Result();
    }

    public override bool WriteValues(SerializableValueSet valueSet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Streaming.StreamingData.WriteArray<object>);
    }

    public int get_CharacterDataLength()
    {
        return Result();
    }

    public CharacterCaptureData get_Item(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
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

    public void set_CharacterDataLength(int value)
    {
        return;
    }

}
