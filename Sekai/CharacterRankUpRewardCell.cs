// Sekai.CharacterRankUpRewardCell
namespace Sekai;

class CharacterRankUpRewardCell
{
    public CharacterRankUpRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(CharacterRankAchieveResource[] characterRankAchieveResources)
    {
        if (x1 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B14;

    B3:
        // cmp w24, w8
        if (ArmCondition.GE) goto B11;

    B14:
        if (x8 == 0) goto B12;
        if (x26 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;

    B8:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x22 == 0) goto B12;
        CallIndirect(x9);
        // cmp x27, x8
        if (ArmCondition.LT) goto B8;
        goto B3;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Setup(MasterResourceBox box)
    {
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x19 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void Setup(ResourceBoxDetail detail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

}
