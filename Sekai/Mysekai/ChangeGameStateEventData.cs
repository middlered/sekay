// Sekai.Mysekai.ChangeGameStateEventData
namespace Sekai.Mysekai;

class ChangeGameStateEventData
{
    public ChangeGameStateEventData(GameStateType status)
    {
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        return Result();
    }

    public GameStateType get_NextState()
    {
        return Result();
    }

    private void set_NextState(GameStateType value)
    {
        return;
    }

}
