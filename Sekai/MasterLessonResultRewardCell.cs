// Sekai.MasterLessonResultRewardCell
namespace Sekai;

class MasterLessonResultRewardCell
{
    public MasterLessonResultRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MasterMasterLessonAchieveResource[] masterLessonAchieveResources)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();

    B38:
        if (x22 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B7;

    B5:

    B6:
        // cmp w25, w8
        if (ArmCondition.GE) goto B36;

    B7:
        if (x8 == 0) goto B35;
        if (x28 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B12;
        // cmp w11, w10
        if (ArmCondition.HS) goto B14;

    B12:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 != 0) goto B15;
        goto B35;

    B14:
        // cmp x9, x8
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 == 0) goto B35;

    B15:
        CallIndirect(x9);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (x22 == 0) goto B35;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B5;
        goto B40;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B21:
        // cmp w8, #2
        if (ArmCondition.LT) goto B5;

    B40:
        goto B25;

    B41:
        // cmp x26, x8
        if (ArmCondition.GE) goto B5;

    B25:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B27;
        // cmp w11, w10
        if (ArmCondition.HS) goto B29;

    B27:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 != 0) goto B30;
        goto B35;

    B29:
        // cmp x9, x8
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 == 0) goto B35;

    B30:
        CallIndirect(x9);
        if (w8 == 0) goto B33;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;
        goto B43;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B43:
        if (x22 == 0) goto B35;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        goto B41;

    B36:
        return;

    B35:
        UnresolvedCall();
    }

    public void Setup(MasterResourceBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B4;
        // cmp w11, w10
        if (ArmCondition.HS) goto B6;

    B4:
        if (x19 != 0) goto B7;
        goto B14;

    B6:
        // cmp x9, x8
        if (x19 == 0) goto B14;

    B7:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x21 == 0) goto B14;
        TailCall(Sekai.UIPartsItemThumbnail.set_Interactable);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B7;

    B5:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 != 0) goto B8;
        goto B14;

    B7:
        // cmp x9, x8
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B14;

    B8:
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B15:
        if (x20 == 0) goto B14;
        TailCall(Sekai.UIPartsItemThumbnail.set_Interactable);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

}
