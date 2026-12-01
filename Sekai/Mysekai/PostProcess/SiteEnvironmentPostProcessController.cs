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
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.DepthOfFieldController.OnUpdate);

    B5:
        UnresolvedCall();
    }

    public void SetFocus(Transform target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if ((w9 & (1UL << 0)) == 0) goto B31;
        if (x0 == 0) goto B32;
        TailCall(Sekai.Mysekai.DepthOfFieldController.SetFocus);

    B31:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B7:
        if (w8 == 0) goto B24;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B32:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B15:
        if (w8 == 0) goto B36;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B34:
        if (w8 == 0) goto B38;

    B35:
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
        if (w8 != 0) goto B33;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B38:
        UnresolvedCall();
        goto B35;
    }

    public void SetFocus(Transform[] targets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        if ((w9 & (1UL << 0)) == 0) goto B31;
        if (x0 == 0) goto B32;
        TailCall(Unresolved);

    B31:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B7:
        if (w8 == 0) goto B24;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B32:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B15:
        if (w8 == 0) goto B36;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B34:
        if (w8 == 0) goto B38;

    B35:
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
        if (w8 != 0) goto B33;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B38:
        UnresolvedCall();
        goto B35;
    }

    public void Setup(EnvironmentPostProcessingView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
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
