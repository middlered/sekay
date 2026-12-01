// Sekai.HonorReleaseInfoSubWindowDialog
namespace Sekai;

class HonorReleaseInfoSubWindowDialog
{
    public HonorReleaseInfoSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(MasterBondsHonor master, int level)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        // cmp w9, #0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        HonorUtility.Instantiate(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        HonorUtility.GetBondsHonorLevelStr(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B11;
        UI.CustomTextMesh.SetText(/* … */);
        MasterBondsHonor.GetLevelDescription(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x22 == 0) goto B11;
        CallIndirect(x9);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B11;
        TailJumpIndirect(x3);

    B11:
        UnresolvedCall();
    }

    public void Setup(MasterBondsHonorWord master, int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.Instantiate(/* … */);
        if (x20 == 0) goto B9;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B9:
        UnresolvedCall();
    }

    public void Setup(MasterHonor master, int level)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.GetHonorMissionProgress(/* … */);
        HonorUtility.CreateHonorImage(/* … */);
        if (x21 == 0) goto B14;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        HonorUtility.GetHonorLevelStr(/* … */);
        System.String.Concat(/* … */);
        if (x22 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        MasterHonor.GetLevelDescription(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x22 == 0) goto B14;
        CallIndirect(x9);
        _ = MasterHonor.ExistsBonus;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        MasterHonor.GetBonus(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);

    B12:
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(MasterHonorBackground master)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        HonorUtility.Instantiate(/* … */);
        if (x20 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        HonorUtility.Instantiate(/* … */);
        if (x20 == 0) goto B10;

    B6:
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B10:
        UnresolvedCall();
    }

    public void Setup(MasterHonorWord master, int rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.Instantiate(/* … */);
        if (x20 == 0) goto B9;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B9:
        UnresolvedCall();
    }

}
