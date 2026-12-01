// Sekai.SuperVirtualLive.LobbyCamera
namespace Sekai.SuperVirtualLive;

class LobbyCamera
{
    public LobbyCamera()
    {
        TailCall(Sekai.Multiplay.VirtualLiveLobbyCamera..ctor);
    }

    public void ActivateCutscene(bool isActive)
    {
        if ((w1 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B10;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailCall(CriWare.CriAtomListener.ActivateListener);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public override void BindFollowTarget(Transform t)
    {
        Multiplay.VirtualLiveLobbyCamera.BindFollowTarget(/* … */);
        TailJumpIndirect(x2);
    }

    private void ResetCameraParameter()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Camera.set_fieldOfView(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.SuperVirtualLive.LobbyCamera.UpdateFogParameter);
    }

    private void UpdateFogParameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalColor);
    }

    public override void UpdateProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        Multiplay.VirtualLiveLobbyCamera.UpdateProcess(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B18;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B9:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B19;
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Transform.set_forward(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(UnityEngine.Transform.set_up);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public CriAtomListener get_Listener()
    {
        return Result();
    }

}
