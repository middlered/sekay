// Sekai.LiveResultBoostScreen
namespace Sekai;

class LiveResultBoostScreen
{
    public LiveResultBoostScreen()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public IEnumerator Play()
    {
        // Generated implementations: 8, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Setup(int boost)
    {
        // cmp w1, #0xa
        if (ArmCondition.GE) goto B11;
        if (x8 == 0) goto B27;
        // cmp w9, w10
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        goto B26;

    B11:
        if (x8 == 0) goto B27;
        // cmp w9, w10
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        // cmp w20, w9
        if (ArmCondition.HS) goto B28;
        if (x0 == 0) goto B27;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;

    B26:
        TailCall(UnityEngine.Transform.set_localPosition);

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

}
