// Sekai.Mysekai.ScreenshotDemo.MysekaiScreenshotDemo
namespace Sekai.Mysekai.ScreenshotDemo;

class MysekaiScreenshotDemo
{
    public MysekaiScreenshotDemo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Rendering.Mysekai.MysekaiCameraCaptureBridge.EndCaptureAll(/* … */);
        Rendering.Mysekai.MysekaiCameraCaptureBridge.ResetFilter(/* … */);
        if (w8 == 0) goto B6;
        TailCall(Sekai.Core.Rendering.RenderConfig.ApplyURP);

    B6:
        UnresolvedCall();
        TailCall(Sekai.Core.Rendering.RenderConfig.ApplyURP);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Core.Rendering.RenderConfig.ApplyMysekaiRP(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 != 0) goto B33;
        goto B6;

    B5:
        if (w8 != 0) goto B33;

    B6:
        UnresolvedCall();

    B33:
        Rendering.Mysekai.MysekaiCameraCaptureBridge.SetFilter(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (w8 != 0) goto B13;
        goto B21;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B29;
        if (w8 == 0) goto B21;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B28;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B22:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(Sekai.Rendering.Mysekai.MysekaiCameraCaptureBridge.StartCapture);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}
