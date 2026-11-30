// Sekai.Mysekai.MysekaiHomeObstacle
namespace Sekai.Mysekai;

class MysekaiHomeObstacle
{
    public MysekaiHomeObstacle(int level, GameObject obstacle)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public int get_Level()
    {
        return Result();
    }

    public GameObject get_Obstacle()
    {
        return Result();
    }

    private void set_Level(int value)
    {
        return;
    }

    private void set_Obstacle(GameObject value)
    {
        TailCall(Unresolved);
    }

}
