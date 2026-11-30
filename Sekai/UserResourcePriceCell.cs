// Sekai.UserResourcePriceCell
namespace Sekai;

class UserResourcePriceCell
{
    public UserResourcePriceCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        if (x21 == 0) goto B11;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B11;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        // cmp w20, w22
        PaletteUtility.GetColorCode(/* … */);
        if (x0 == 0) goto B11;
        UIPartsThumbnail.set_Enabled(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public bool get_IsValid()
    {
        return Result();
    }

    private void set_IsValid(bool value)
    {
        return;
    }

}
