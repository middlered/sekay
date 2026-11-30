// Sekai.LiveCostumeInfoDialog
namespace Sekai;

class LiveCostumeInfoDialog
{
    public LiveCostumeInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(MasterCostume3DDataModel costume3D, UnitType selectUnitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        _ = MasterCostume3DDataModel.Name;
        if (x21 == 0) goto B5;
        CallIndirect(x9);
        LiveCostumeInfoDialog.SetupDesigner(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(MasterCostume3DShopItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w21 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (w22 == 0) goto B6;

    B5:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);

    B6:
        if (x0 == 0) goto B11;
        System.String.Replace(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        TailCall(Sekai.LiveCostumeInfoDialog.SetupDesigner);

    B9:
        if (w22 != 0) goto B5;
        goto B6;

    B11:
        UnresolvedCall();
    }

    private void SetupDesigner(MasterCostume3DDataModel costume3D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        _ = MasterCostume3DDataModel.Designer;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B10:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = MasterCostume3DDataModel.Designer;
        if (x19 == 0) goto B14;
        TailJumpIndirect(x3);

    B14:
        UnresolvedCall();
    }

}
