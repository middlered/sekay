// Sekai.Streaming.ReceiveStatusAccepter.SoundInfo
namespace Sekai.Streaming;

class ReceiveStatusAccepter.SoundInfo
{
    public SoundInfo()
    {
        TailCall(System.Object..ctor);
    }

    public SoundInfo(ReceiveStatusAccepter.SoundInfo info)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public SoundInfo(StageStatus status, ReceiveStatusAccepter.SoundInfo.InfoType type)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B5;
        if (w21 != 0) goto B4;
        if (x20 == 0) goto B7;

    B4:
        return Result();

    B5:
        if (x20 == 0) goto B7;
        return Result();

    B7:
        UnresolvedCall();
    }

    public ReceiveStatusAccepter.SoundInfo Copy(ReceiveStatusAccepter.SoundInfo info)
    {
        if (x1 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public ReceiveStatusAccepter.SoundInfo Copy(StageStatus status)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        if (x1 == 0) goto B7;
        return Result();

    B4:
        if (x1 == 0) goto B7;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public ReceiveStatusAccepter.SoundInfo Copy(StageStatus status, ReceiveStatusAccepter.SoundInfo.InfoType type)
    {
        // cmp w2, #1
        if (ArmCondition.EQ) goto B4;
        if (w2 != 0) goto B6;
        if (x1 == 0) goto B7;
        return Result();

    B4:
        if (x1 == 0) goto B7;

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool Equals(ReceiveStatusAccepter.SoundInfo other)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.NE) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B7:

    B8:
        return Result();

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w24, #0
        UnresolvedCall();
        // cmp w8, #0
        // cmp w22, w21
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // cmp x8, x9
        if (ArmCondition.NE) goto B24;
        // fcmp s0, s1
        return Result();

    B24:
        return Result();
    }

    public bool IsPlayTiming(long ticks, long playTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B7;
        // cmp x21, x19
        return Result();

    B7:
        // cmp x21, #1
        return Result();
    }

}
