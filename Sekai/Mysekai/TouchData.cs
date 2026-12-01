// Sekai.Mysekai.TouchData
namespace Sekai.Mysekai;

class TouchData
{
    public TouchData(int id, Vector2 start)
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public void UpdateTouchTime()
    {
        // fcmp s8, s0
        if (ArmCondition.PL) goto B2;
        _ = UnityEngine.Time.deltaTime;

    B2:
        return;
    }

    public Vector2 get_CurrentPosition()
    {
        return Result();
    }

    public Vector2 get_Delta()
    {
        return Result();
    }

    public int get_PointerID()
    {
        return Result();
    }

    public Vector2 get_StartPosition()
    {
        return Result();
    }

    public float get_touchingTime()
    {
        return Result();
    }

    public void set_CurrentPosition(Vector2 value)
    {
        return;
    }

    public void set_Delta(Vector2 value)
    {
        return;
    }

    private void set_PointerID(int value)
    {
        return;
    }

    private void set_StartPosition(Vector2 value)
    {
        return;
    }

    private void set_touchingTime(float value)
    {
        return;
    }

}
