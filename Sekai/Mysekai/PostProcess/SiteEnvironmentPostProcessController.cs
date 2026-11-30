// Sekai.Mysekai.PostProcess.SiteEnvironmentPostProcessController
namespace Sekai.Mysekai.PostProcess;

class SiteEnvironmentPostProcessController
{
    public SiteEnvironmentPostProcessController()
    {
        TailCall(System.Object..ctor);
    }

    public void OnUpdate(float deltaTime, FieldCamera fieldCamera)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.DepthOfFieldController.OnUpdate);

    B2:
        UnresolvedCall();
    }

    public void SetFocus(Transform target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.DepthOfFieldController.SetFocus);

    B5:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B7:
        if (w8 == 0) goto B24;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B21;

    B13:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B15:
        if (w8 == 0) goto B28;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
    }

    public void SetFocus(Transform[] targets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B13;
        TailCall(Unresolved);

    B5:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B7:
        if (w8 == 0) goto B24;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B21;

    B13:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B15:
        if (w8 == 0) goto B28;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
    }

    public void Setup(EnvironmentPostProcessingView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.DepthOfFieldController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.DepthOfFieldController.Setup);

    B6:
        UnresolvedCall();
    }

}
