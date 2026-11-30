// Sekai.MaterialExchangeCostSelectDialogCell
namespace Sekai;

class MaterialExchangeCostSelectDialogCell
{
    public MaterialExchangeCostSelectDialogCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Deselect()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Select()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MaterialExchangeCostSelectDialogCellViewData viewData, Action onClick)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        MaterialExchangeCostSelectDialogCell.SetupThumbnail(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void SetupThumbnail(UIPartsThumbnail thumbnail, MaterialExchangeCostSelectDialogCellViewData viewData, Action onClick)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        if (x19 == 0) goto B19;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B6:
        System.Object.GetType(/* … */);
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;

    B17:
        if (x20 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UIPartsItemThumbnail.Setup(/* … */);
        UIPartsItemThumbnail.set_Interactable(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        UIPartsThumbnail.SetSize(/* … */);
        UIPartsItemThumbnail.SetButtonSE(/* … */);
        TailCall(Sekai.UIPartsItemThumbnail.SetClickDetectorRaycastPaddng);

    B19:
        UnresolvedCall();
    }

}
