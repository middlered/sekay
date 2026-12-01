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
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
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
        // cmp w8, #4
        if (ArmCondition.GT) goto B50;
        // cmp w8, #1
        if (ArmCondition.LE) goto B54;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #4
        if (ArmCondition.NE) goto B44;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        return;

    B50:
        // cmp w8, #6
        if (ArmCondition.LE) goto B56;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B32;
        // cmp w8, #9
        if (ArmCondition.NE) goto B44;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B54:
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B56:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #6
        if (ArmCondition.NE) goto B44;

    B23:
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B26:
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B29:
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B32:
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B35:
        if (x8 == 0) goto B43;
        if (x19 == 0) goto B43;
        goto B41;

    B38:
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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void HideNewBadge()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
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
