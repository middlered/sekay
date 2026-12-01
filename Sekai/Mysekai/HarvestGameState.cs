// Sekai.Mysekai.HarvestGameState
namespace Sekai.Mysekai;

class HarvestGameState
{
    public HarvestGameState()
    {
        TailCall(System.Object..ctor);
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B15;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.ScreenLayerMysekaiCommon.SetClickDetectorActive(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B14:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCommon.SetClickDetectorActive);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
