// Sekai.Mysekai.SketchGameState
namespace Sekai.Mysekai;

class SketchGameState
{
    public SketchGameState()
    {
        TailCall(System.Object..ctor);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B7;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B7:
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
