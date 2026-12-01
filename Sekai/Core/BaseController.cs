// Sekai.Core.BaseController
namespace Sekai.Core;

class BaseController
{
    public BaseController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.ApplicationLogger.SetLogWritingType);

    B4:
        UnresolvedCall();
    }

    public void CancelExit()
    {
        return;
    }

    private void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;

    B5:
        TailCall(Sekai.ApplicationLogger.SetLogWritingType);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B12:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B5;

    B8:
        UnresolvedCall();
    }

    public void Exit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ApplicationLogger.SetLogWritingType);

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void OnApplicationFocus(bool hasFocus)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailJumpIndirect(x3);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailJumpIndirect(x3);
    }

    private void OnApplicationQuit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.isEditor;
        return;
    }

    protected virtual void OnAwake()
    {
        return;
    }

    protected virtual void OnDisable()
    {
        return;
    }

    protected virtual void OnEnable()
    {
        return;
    }

    protected virtual void OnExit()
    {
        return;
    }

    public virtual void OnRenderGUI()
    {
        return;
    }

    protected virtual void OnSystemPause(bool pause)
    {
        return;
    }

    protected virtual void OnUpdate()
    {
        return;
    }

}
