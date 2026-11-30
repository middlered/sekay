// Sekai.Multiplay.VirtualLiveLobbyIconView
namespace Sekai.Multiplay;

class VirtualLiveLobbyIconView
{
    public VirtualLiveLobbyIconView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClickAnimation()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    private void CreateIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B6:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        // cmp w8, #9
        if (ArmCondition.HI) goto B44;
        TailJumpIndirect(x10);
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        return;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;

    B41:
        UnityEngine.U2D.SpriteAtlas.GetSprite(/* … */);
        if (x20 == 0) goto B43;
        TailCall(UnityEngine.SpriteRenderer.set_sprite);

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void HideNewBadge()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveLobbyIcon icon, Camera lobbyCamera, Camera uiCamera, bool showsNewIcon = false)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Multiplay.VirtualLiveLobbyIconView.CreateIcon);

    B2:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveLobbyIcon icon, Camera lobbyCamera, bool showsNewIcon = false)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Multiplay.VirtualLiveLobbyIconView.CreateIcon);

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.Transform.set_rotation);

    B10:
        UnresolvedCall();
    }

    public EventSystemGestureHandler get_GestureHandler()
    {
        return Result();
    }

}
