// Sekai.AreaTransitioner
namespace Sekai;

class AreaTransitioner
{
    public AreaTransitioner()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.AreaTransitioner.Initialized);
    }

    private void EnableWipe(bool isEnable)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void EnableZoom(bool isEnable)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void FadeIn(AreaTransitioner.TransitionType type, Vector3 position, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        UnresolvedCall();
        AreaTransitioner.InitComponent(/* … */);
        // cmp w8, #1
        if (ArmCondition.LE) goto B22;
        // cmp w9, #2
        if (ArmCondition.HS) goto B24;
        if (x0 == 0) goto B19;
        TailCall(Sekai.SekaiTransitionController.FadeIn);

    B22:
        if (w8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B19;
        TailCall(Sekai.AreaTransitionTextureZoomFader.FadeIn);

    B24:
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B27;

    B25:
        if (x20 != 0) goto B16;
        goto B19;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B19;
        TailCall(Sekai.TextureWipeController.FadeIn);

    B7:
        return;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B27:
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B16:
        TailCall(Sekai.ColorFader.Play);

    B19:
        UnresolvedCall();
    }

    public void FadeOut(AreaTransitioner.TransitionType type, Vector3 position, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        UnresolvedCall();
        AreaTransitioner.InitComponent(/* … */);
        // cmp w8, #2
        if (ArmCondition.GT) goto B25;
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #2
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B18;
        TailCall(Sekai.SekaiTransitionController.FadeOut);

    B25:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #5
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B17;
        TailJumpIndirect(x2);

    B17:
        return;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B18;
        TailCall(Sekai.TextureWipeController.FadeOut);

    B7:
        if (x0 == 0) goto B18;
        TailCall(Sekai.SekaiTransitionController.FadeOut);

    B29:
        if (x0 == 0) goto B18;
        TailCall(Sekai.AreaTransitionTextureZoomFader.FadeOut);

    B9:
        if (x0 == 0) goto B18;
        TailCall(Sekai.SekaiTransitionController.FadeOutSimple);

    B18:
        UnresolvedCall();
    }

    private void InitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w9, #3
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B32;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B33;
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        goto B27;

    B22:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;

    B27:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.GameObject.SetActive);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    public void Initialized()
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private void OnFinishedFadeIn()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        UnresolvedCall();
    }

    private void OnFinishedFadeOut()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B3:
        UnresolvedCall();
    }

    public void SetTexture(Texture texture)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.TextureWipeController.SetMaskTexture);

    B4:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public AreaTransitioner.TransitionType get_CurrentTransitionType()
    {
        return Result();
    }

}
