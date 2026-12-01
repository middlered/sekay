// Sekai.Core.Streaming.LightOverrideData
namespace Sekai.Core.Streaming;

class LightOverrideData
{
    public LightOverrideData()
    {
        TailCall(System.Object..ctor);
    }

    public void DeepCopy(LightOverrideData data)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        return;

    B2:
        UnresolvedCall();
    }

    private int GetGroupElementCount(int allLightCount)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        return Result();

    B4:
        if (x8 == 0) goto B10;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public int GetIndexInCustomGroup(int indexInAllGroup)
    {
        if (x10 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        // cmp w11, w1
        if (ArmCondition.EQ) goto B6;
        // cmp w8, w9
        if (ArmCondition.NE) goto B3;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public int GetIndexInGroup(int indexInAllGroup)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B3:
        return Result();

    B12:
        if (x9 == 0) goto B11;
        // cmp w10, #1
        if (ArmCondition.LT) goto B3;

    B7:
        // cmp w11, w1
        if (ArmCondition.EQ) goto B10;
        // cmp x10, x8
        if (ArmCondition.NE) goto B7;
        goto B3;

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public int GetIndexInRepeatGroup(int indexInAllGroup)
    {
        return Result();
    }

    public float GetIndexOffset(int indexInGroup, int allLightCount)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        goto B13;

    B3:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        goto B8;

    B6:
        if (x8 == 0) goto B9;

    B8:

    B13:

    B14:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsInCustomGroup(int indexInAllGroup)
    {
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        // cmp w10, w1
        if (ArmCondition.NE) goto B5;
        return Result();

    B4:
        return Result();

    B5:

    B13:
        // cmp w8, w11
        if (ArmCondition.EQ) goto B15;
        // cmp w12, w1
        if (ArmCondition.NE) goto B13;

    B15:
        // cmp w10, w8
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool IsInGroup(int indexInAllGroup)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp w9, w8
        return Result();

    B13:
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        // cmp w10, w1
        if (ArmCondition.NE) goto B15;

    B6:
        return Result();

    B7:
        return Result();

    B15:

    B16:
        // cmp x8, x11
        if (ArmCondition.EQ) goto B18;
        // cmp w12, w1
        if (ArmCondition.NE) goto B16;

    B18:
        // cmp x10, x8
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool IsInRepeatGroup(int indexInAllGroup)
    {
        // cmp w9, w8
        return Result();
    }

}
