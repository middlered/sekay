// Sekai.Mysekai.NormalGameState
namespace Sekai.Mysekai;

class NormalGameState
{
    public NormalGameState()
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
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B21;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B10:
        if (x19 == 0) goto B19;
        Mysekai.ScreenLayerMysekaiCommon.SetClickDetectorActive(/* … */);

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B19;
        _ = Mysekai.FieldCamera.PrevState;
        // cmp w0, #9
        if (ArmCondition.EQ) goto B23;
        _ = Mysekai.FieldCamera.PrevState;
        if (w0 == 0) goto B23;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B23:
        TailCall(Sekai.Mysekai.FieldCamera.ForceChangeState);

    B19:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B20;

    B18:
        _ = ScreenManager.Instance;
        if (w9 == 0) goto B21;

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B16;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B20:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w9 != 0) goto B19;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B13:
        if (x19 == 0) goto B17;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiCommon.SetClickDetectorActive);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
