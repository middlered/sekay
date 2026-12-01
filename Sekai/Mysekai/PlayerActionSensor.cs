// Sekai.Mysekai.PlayerActionSensor
namespace Sekai.Mysekai;

class PlayerActionSensor
{
    public PlayerActionSensor(MysekaiUniqueID uid, float radius, Transform point)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public PlayerActionSensor(float radius, Transform point)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnPlayerCollisionEnter()
    {
        return;
    }

    public void OnPlayerCollisionExit()
    {
        return;
    }

    public void SetSensorType(MysekaiPlayerActionType type)
    {
        return;
    }

    public MysekaiCollisionType get_CollisionType()
    {
        return Result();
    }

    public Vector3 get_Dir()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.get_forward);

    B5:
        UnresolvedCall();
    }

    public MysekaiPlayerActionType get_PlayerActionType()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B6:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.get_position);

    B8:
        UnresolvedCall();
    }

    public float get_Radius()
    {
        return Result();
    }

    public MysekaiUniqueID get_UniqueId()
    {
        return Result();
    }

    private void set_PlayerActionType(MysekaiPlayerActionType value)
    {
        return;
    }

}
