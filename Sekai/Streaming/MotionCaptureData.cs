// Sekai.Streaming.MotionCaptureData
namespace Sekai.Streaming;

class MotionCaptureData
{
    static MotionCaptureData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B13;

    B7:
        if (x8 == 0) goto B6;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Streaming.Signature.AddSignature(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    public MotionCaptureData(CompressType compress = (CompressType)2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public MotionCaptureData Add(UdpPoseData src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x23 == 0) goto B8;
        // cmp w1, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 != 0) goto B16;
        goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<Streaming.PoseData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B16:
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B8;
        Streaming.PoseData.Copy(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public MotionCaptureData Add(int characterId, PoseData src, long timeStamp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x23 == 0) goto B9;
        // cmp w1, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 != 0) goto B7;
        goto B9;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<Streaming.PoseData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B9;
        Streaming.PoseData.Copy(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public override void AddTime(long ticks)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w22, #1
        if (ArmCondition.LT) goto B7;

    B4:
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        // cmp w22, w21
        if (ArmCondition.NE) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public MotionCaptureData Copy(MotionCaptureData src)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B19:
        if (x25 == 0) goto B15;
        // cmp w21, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<Streaming.PoseData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B23:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Streaming.PoseData.Copy(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B19;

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
