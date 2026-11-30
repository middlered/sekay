// Sekai.CardSkillInfo
namespace Sekai;

class CardSkillInfo
{
    public CardSkillInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(CardViewDataBase cardViewData)
    {
        if (x1 == 0) goto B2;
        // cmp w8, #0
        TailCall(Sekai.CardSkillInfo.SetupInternal);

    B2:
        UnresolvedCall();
    }

    public void Setup(MasterCard masterCard, bool isShowSkillMax = false, bool isTrained = false)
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
        TailCall(Sekai.CardSkillInfo.SetupInternal);
    }

    private void SetupInternal(MasterCard masterCard, int skillLevel, bool isTrained, bool isShowSkillMax = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B15;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x24 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B7;
        if ((w23 & (1UL << 0)) == 0) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B8;

    B7:

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CardUtility.GetDisplaySkillDescription(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x19 == 0) goto B15;
        CallIndirect(x9);
        return;

    B15:
        UnresolvedCall();
    }

    private void UpdateView(string skillName, string description)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x20 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

}
