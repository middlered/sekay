// Sekai.UIPartsLoadingCircle
namespace Sekai;

class UIPartsLoadingCircle
{
    public UIPartsLoadingCircle()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnValidate()
    {
        TailCall(Sekai.UIPartsLoadingCircle.UpdateView);
    }

    public void SetReferenceTween(UIPartsLoadingCircle masterTween)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B12;
        // cmp w10, w9
        if (ArmCondition.NE) goto B13;

    B7:
        // cmp w9, w10
        if (ArmCondition.GE) goto B25;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B17:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B21:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Start()
    {
        TailCall(Sekai.UIPartsLoadingCircle.UpdateView);
    }

    private void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #3
        if (ArmCondition.HI) goto B4;
        goto B5;

    B4:

    B5:
        PaletteUtility.GetColor(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x20 == 0) goto B11;
        AtlasImage.set_SpriteName(/* … */);
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void set_Enable(bool value)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void set_TweenBehaviour(TweenBase.BehaviourType value)
    {
        if (x9 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x10 == 0) goto B6;
        if (ArmCondition.NE) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
