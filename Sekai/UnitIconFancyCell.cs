// Sekai.UnitIconFancyCell
namespace Sekai;

class UnitIconFancyCell
{
    public UnitIconFancyCell()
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

    public override void UpdateContent(VirtualLivePenlightSelectorUnitIconConfiguration configuration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B20;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B5:
        _ = VirtualLivePenlightSelectorUnitIconConfiguration.ExistMasterPenlightColor;
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B6:
        if (x8 == 0) goto B20;
        goto B13;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B9:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        _ = VirtualLivePenlightSelectorUnitIconConfiguration.ExistMasterPenlightColor;
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        if (x8 == 0) goto B20;

    B13:
        if (x21 == 0) goto B20;
        AtlasImage.set_SpriteName(/* … */);
        _ = VirtualLivePenlightSelectorUnitIconConfiguration.ExistMasterPenlightColor;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x11 != 0) goto B18;
        goto B20;

    B17:
        if (x11 == 0) goto B20;

    B18:
        if (x20 == 0) goto B20;
        TailJumpIndirect(x2);

    B20:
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
