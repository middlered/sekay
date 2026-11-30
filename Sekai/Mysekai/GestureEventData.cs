// Sekai.Mysekai.GestureEventData
namespace Sekai.Mysekai;

class GestureEventData
{
    public GestureEventData(GestureType gesture, List<TouchData> list)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        TailCall(Unresolved);
    }

    public void ChangeState(InputState state)
    {
        return;
    }

    public float get_DeltaFloat()
    {
        return Result();
    }

    public Vector2 get_DeltaVector2()
    {
        return Result();
    }

    public GestureType get_Gesture()
    {
        return Result();
    }

    public Vector2 get_Position()
    {
        return Result();
    }

    public InputState get_State()
    {
        return Result();
    }

    public List<TouchData> get_TouchDataList()
    {
        return Result();
    }

    public void set_DeltaFloat(float value)
    {
        return;
    }

    public void set_DeltaVector2(Vector2 value)
    {
        return;
    }

    private void set_Gesture(GestureType value)
    {
        return;
    }

    public void set_Position(Vector2 value)
    {
        return;
    }

    private void set_State(InputState value)
    {
        return;
    }

    private void set_TouchDataList(List<TouchData> value)
    {
        TailCall(Unresolved);
    }

}
