// Sekai.UIPartsRewardListInfoCell
namespace Sekai;

class UIPartsRewardListInfoCell
{
    public UIPartsRewardListInfoCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void InitializeThumbnail(string itemName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x0 == 0) goto B11;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B11;
        UIPartsItemThumbnail.set_Interactable(/* … */);

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B11:
        UnresolvedCall();
    }

    public virtual void Setup(UserResource resource, string itemName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B13;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;
        // cmp w12, w10
        if (ArmCondition.LO) goto B10;

    B7:
        // cmp x10, x9
        goto B11;

    B8:
        goto B11;

    B9:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.UIPartsRewardListInfoCell.InitializeThumbnail);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void Setup(MasterResourceBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w9 == 0) goto B14;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.HS) goto B11;
        // cmp w12, w10
        if (ArmCondition.LO) goto B12;

    B7:
        // cmp x10, x9
        UnresolvedCall();
        if (x20 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B13;

    B10:
        TailCall(Sekai.UIPartsRewardListInfoCell.InitializeThumbnail);

    B11:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public void Setup(UserResource resource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B13;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;
        // cmp w12, w10
        if (ArmCondition.LO) goto B10;

    B7:
        // cmp x10, x9
        goto B11;

    B8:
        goto B11;

    B9:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B10:

    B11:
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        TailCall(Sekai.UIPartsRewardListInfoCell.InitializeThumbnail);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void Setup(UserResource resource, int quantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B21;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;
        // cmp w12, w10
        if (ArmCondition.LO) goto B10;

    B7:
        // cmp x10, x9
        goto B11;

    B8:
        goto B11;

    B9:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B10:

    B11:
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        if (x22 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B14:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.GetFormat(/* … */);
        UIPartsRewardListInfoCell.InitializeThumbnail(/* … */);
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(string assetBundleName, string fileName, string itemName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B13;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;
        // cmp w12, w10
        if (ArmCondition.LO) goto B10;

    B7:
        // cmp x10, x9
        goto B11;

    B8:
        goto B11;

    B9:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B10:

    B11:
        UnresolvedCall();
        TailCall(Sekai.UIPartsRewardListInfoCell.InitializeThumbnail);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

}
