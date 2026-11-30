// Sekai.UIPartsMasterLevel
namespace Sekai;

class UIPartsMasterLevel
{
    public UIPartsMasterLevel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnEnable()
    {
        TailCall(Sekai.UIPartsMasterLevel.SetupTween);
    }

    private void SetReferenceTween(TweenAlpha tween)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void SetReferenceTween(TweenPosition tween)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    private void SetReferenceTween(TweenScale tween)
    {
        if (x0 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetReferenceTween(UIPartsMasterLevel master)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void Setup(UIPartsMasterLevel.Size size, int masterLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        // cmp w22, w20
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w20
        if (ArmCondition.GT) goto B8;
        if (w21 == 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B10;

    B7:
        AtlasImage.set_SpriteName(/* … */);
        UIPartsMasterLevel.SetupTween(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 != 0) goto B7;

    B10:
        UnresolvedCall();
    }

    public void SetupTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        TailJumpIndirect(x3);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public bool get_IsShowZero()
    {
        return Result();
    }

    public void set_IsShowZero(bool value)
    {
        return;
    }

}
