// Sekai.Mysekai.Inventory.ColorSelectorCell
namespace Sekai.Mysekai.Inventory;

class ColorSelectorCell
{
    public ColorSelectorCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        TailCall(FancyScrollView.FancyCell<__Il2CppFullySharedGenericType, object>..ctor);
    }

    private void OnEnable()
    {
        TailJumpIndirect(x2);
    }

    private void Start()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public override void UpdateContent(FixtureColorData itemData)
    {
        if (x1 == 0) goto B5;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public override void UpdatePosition(float position)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B6;
        UnityEngine.Animator.Play(/* … */);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Animator.set_speed);

    B6:
        UnresolvedCall();
    }

}
