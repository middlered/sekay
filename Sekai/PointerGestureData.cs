// Sekai.PointerGestureData
namespace Sekai;

class PointerGestureData
{
    public PointerGestureData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x24 == 0) goto B15;
        if (w9 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 == 0) goto B15;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x23 == 0) goto B15;
        if (w9 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B15;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public float get_DeltaScale()
    {
        return Result();
    }

    public float get_Distance()
    {
        return Result();
    }

    public Vector2[] get_DragDelta()
    {
        return Result();
    }

    public Vector2 get_FlickVector()
    {
        return Result();
    }

    public bool get_IsFlickBottom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B6;

    B3:
        // fcmp s0, #0.0
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B3;

    B6:
        return Result();
    }

    private bool get_IsFlickHorizontal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        return Result();
    }

    public bool get_IsFlickLeft()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B6;

    B3:
        // fcmp s0, #0.0
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B3;

    B6:
        return Result();
    }

    public bool get_IsFlickRight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B6;

    B3:
        // fcmp s0, #0.0
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B3;

    B6:
        return Result();
    }

    public bool get_IsFlickTop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B6;

    B3:
        // fcmp s0, #0.0
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B3;

    B6:
        return Result();
    }

    private bool get_IsFlickVertical()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s0, s1
        return Result();
    }

    public float get_NormalizeDeltaScale()
    {
        return Result();
    }

    public int get_PointerCount()
    {
        return Result();
    }

    public PointerEventData get_PointerEventData()
    {
        return Result();
    }

    public float get_PrevDistance()
    {
        return Result();
    }

    public int get_PrevPointerCount()
    {
        return Result();
    }

    public Vector2[] get_ScreenPosition()
    {
        return Result();
    }

    public void set_DeltaScale(float value)
    {
        return;
    }

    public void set_Distance(float value)
    {
        return;
    }

    public void set_DragDelta(Vector2[] value)
    {
        TailCall(Unresolved);
    }

    public void set_FlickVector(Vector2 value)
    {
        return;
    }

    public void set_NormalizeDeltaScale(float value)
    {
        return;
    }

    public void set_PointerCount(int value)
    {
        return;
    }

    public void set_PointerEventData(PointerEventData value)
    {
        TailCall(Unresolved);
    }

    public void set_PrevDistance(float value)
    {
        return;
    }

    public void set_PrevPointerCount(int value)
    {
        return;
    }

    public void set_ScreenPosition(Vector2[] value)
    {
        TailCall(Unresolved);
    }

}
