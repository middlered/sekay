// Sekai.Mysekai.CutSceneGameState
namespace Sekai.Mysekai;

class CutSceneGameState
{
    public CutSceneGameState()
    {
        TailCall(System.Object..ctor);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B17;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B17:
        ScreenManager.GetCurrentUIScreenType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B16;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.PushUIScreen(/* … */);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B16:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public void OnUpdate()
    {
        return;
    }

}
