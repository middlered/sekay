// Sekai.LifeView
namespace Sekai;

class LifeView
{
    public LifeView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);
    }

    public void CalculateButtonBounds(Camera camera)
    {
        if (x0 == 0) goto B2;
        LiveSpriteButton.CalculateBounds(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.LiveSpriteButton.CalculateBounds);

    B4:
        return;
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_localScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B11;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.NumberView.UpdateNumber);

    B11:
        UnresolvedCall();
    }

    public void Excute(int life)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s8, s0
        if (ArmCondition.LE) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        goto B7;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:

    B7:
        if (x21 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        // fcmp s8, s0
        if (ArmCondition.LE) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B15;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:

    B15:
        if (x21 == 0) goto B21;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B21;
        NumberView.UpdateNumber(/* … */);
        if (x0 == 0) goto B21;
        TailCall(Sekai.NumberView.UpdateNumber);

    B21:
        UnresolvedCall();
    }

    public void Setup(Action callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = UnityEngine.SpriteRenderer.size;
        if (x0 == 0) goto B32;
        _ = UnityEngine.SpriteRenderer.size;
        if (x21 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        NumberView.Setup(/* … */);
        if (x21 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        ColorUtility.Create(/* … */);
        ColorUtility.Create(/* … */);
        NumberView.Setup(/* … */);
        LifeView.SetupButton(/* … */);
        TailCall(Sekai.LifeView.Clear);

    B32:
        UnresolvedCall();
    }

    private void SetupButton(Action callback)
    {
        // Generated implementations: 2, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B22;
        LiveSpriteButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B22;
        TailCall(Sekai.LiveSpriteButton.Setup);

    B15:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

}
