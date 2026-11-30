// Sekai.CameraSizeUpdater
namespace Sekai;

class CameraSizeUpdater
{
    public CameraSizeUpdater()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.CameraSizeUpdater.UpdateOrthographicSize);
    }

    private void UpdateOrthographicSize()
    {
        _ = UnityEngine.Screen.height;
        _ = UnityEngine.Screen.width;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        // fcmp s1, s2
        // ccmp w8, #1, #4, gt
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Camera.set_orthographicSize);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Camera.set_orthographicSize);

    B6:
        UnresolvedCall();
    }

    public float get_BaseHeight()
    {
        return Result();
    }

    public float get_BaseOrthographicSize()
    {
        return Result();
    }

    public float get_BaseWidth()
    {
        return Result();
    }

    public float get_OrthographicSize()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Camera.get_orthographicSize);

    B2:
        UnresolvedCall();
    }

}
