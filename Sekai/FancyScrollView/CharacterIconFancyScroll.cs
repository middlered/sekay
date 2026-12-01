// Sekai.FancyScrollView.CharacterIconFancyScroll
namespace Sekai.FancyScrollView;

class CharacterIconFancyScroll
{
    public CharacterIconFancyScroll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>..ctor);
    }

    protected override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnUpdateSelection(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public override void SelectCell(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w9, w1
        if (ArmCondition.NE) goto B10;
        return;

    B10:
        TailCall(Sekai.FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.SelectCell);

    B6:
        UnresolvedCall();
    }

    public void SetOnUpdateSelectionCallback(Action onUpdateSelectionCallback)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    protected override GameObject get_CellPrefab()
    {
        return Result();
    }

}
