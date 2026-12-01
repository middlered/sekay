// Sekai.CustomProfile.EditCategoryButton
namespace Sekai.CustomProfile;

class EditCategoryButton
{
    public EditCategoryButton()
    {
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 28 bytes total.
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

    private string GetCategoryName(ContentCategoryType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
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

    B9:
        // cmp w9, #9
        if (ArmCondition.HI) goto B5;
        if (w8 != 0) goto B6;
        goto B7;

    B5:
        if (w8 == 0) goto B7;

    B6:
        TailCall(Sekai.WordingManager.Get);

    B7:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    private void Refresh(EditCategoryButton.CategoryViewData data)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B18;
        goto B7;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B18;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        // cmp w21, w22
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w22
        if (ArmCondition.NE) goto B6;
        if (x0 != 0) goto B20;

    B18:
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        if (x8 == 0) goto B18;
        CustomProfile.EditCategoryButton.GetCategoryName(/* … */);
        if (x19 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        return;
    }

    protected override void SetSelected(bool isSelect)
    {
        if (x8 == 0) goto B7;
        // cmp w1, #0
        PaletteUtility.GetColor(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        // cmp w19, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    protected override void SetView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.CustomProfile.EditCategoryButton.Refresh);
    }

}
