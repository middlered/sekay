// Sekai.Mysekai.JoyStickEventData
namespace Sekai.Mysekai;

class JoyStickEventData
{
    public JoyStickEventData()
    {
        TailCall(Sekai.Mysekai.MysekaiEventDataBase..ctor);
    }

    public void ChangeState(InputState state)
    {
        return;
    }

    public Vector2 get_Direction()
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

    public void set_Direction(Vector2 value)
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

}
