// Sekai.DoubleSkillInfoDialog
namespace Sekai;

class DoubleSkillInfoDialog
{
    public DoubleSkillInfoDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(CardViewDataBase cardViewData)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.DoubleSkillInfoDialog.SetupInternal);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterCard masterCard, bool isShowSkillMax = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w19 == 0) goto B6;

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetSkillLvMax(/* … */);
        goto B9;

    B5:
        UnresolvedCall();
        if (w19 != 0) goto B2;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CardUtility.GetCurrentSkillLevel(/* … */);

    B9:
        TailCall(Sekai.DoubleSkillInfoDialog.SetupInternal);
    }

    private void SetupInternal(MasterCard masterCard, int skillLevel, bool isShowSkillMax = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B10;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CardUtility.GetDisplaySkillDescription(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x25 == 0) goto B10;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B10;
        CardUtility.GetDisplaySkillDescription(/* … */);
        DoubleSkillInfoDialog.UpdateView(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateView(string skillName, string description, string doubleSkillName, string doubleSkillDescription)
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x23 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

}
