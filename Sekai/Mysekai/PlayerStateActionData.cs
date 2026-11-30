// Sekai.Mysekai.PlayerStateActionData
namespace Sekai.Mysekai;

class PlayerStateActionData
{
    public PlayerStateActionData()
    {
        TailCall(System.Object..ctor);
    }

    public void SetDestinationThreshold(float value)
    {
        return;
    }

    public void SetInputVec(Vector3 vector)
    {
        return;
    }

    public void SetInterceptFlag(bool flag)
    {
        return;
    }

    public void SetIsStoppedNoPositionChangeOverPeriod(bool flag)
    {
        return;
    }

    public void SetLookAtTarget(GameObject obj)
    {
        TailCall(Unresolved);
    }

    public void SetTargetPos(Vector3 pos)
    {
        return;
    }

    public void SetTargetUniqueID(MysekaiUniqueID uid)
    {
        TailCall(Unresolved);
    }

    public bool get_CanIntercept()
    {
        return Result();
    }

    public float get_DestinationThreshold()
    {
        return Result();
    }

    public Vector3 get_InputVec()
    {
        return Result();
    }

    public bool get_IsStoppedNoPositionChangeOverPeriod()
    {
        return Result();
    }

    public GameObject get_LookAtObject()
    {
        return Result();
    }

    public Vector3 get_TargetPosition()
    {
        return Result();
    }

    public MysekaiUniqueID get_TargetUID()
    {
        return Result();
    }

    private void set_CanIntercept(bool value)
    {
        return;
    }

    private void set_DestinationThreshold(float value)
    {
        return;
    }

    private void set_InputVec(Vector3 value)
    {
        return;
    }

    private void set_IsStoppedNoPositionChangeOverPeriod(bool value)
    {
        return;
    }

    private void set_LookAtObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_TargetPosition(Vector3 value)
    {
        return;
    }

    private void set_TargetUID(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
