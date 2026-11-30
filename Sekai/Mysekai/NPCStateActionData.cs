// Sekai.Mysekai.NPCStateActionData
namespace Sekai.Mysekai;

class NPCStateActionData
{
    public NPCStateActionData()
    {
        TailCall(System.Object..ctor);
    }

    public void SetLookAtTarget(GameObject obj)
    {
        TailCall(Unresolved);
    }

    public void SetTargetPos(Vector3 pos)
    {
        return;
    }

    public GameObject get_LookAtObject()
    {
        return Result();
    }

    public Vector3 get_TargetPosition()
    {
        return Result();
    }

    private void set_LookAtObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetPosition(Vector3 value)
    {
        return;
    }

}
