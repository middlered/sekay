// Sekai.CardSkillInfo
namespace Sekai;

class CardSkillInfo
{
    public CardSkillInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool IsOverSkillScoreUpLimit(MasterCard masterCard, int skillLv, bool isTrained, out int scoreUpRateLimit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.IsSkillScoreUpLimitEventInSession(/* … */);
        if (w0 == 0) goto B17;
        EventUtility.GetMasterEventInSession(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterEventSkillScoreUpLimit(/* … */);
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B18;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B13;
        if (w22 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterSkill(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        CardUtility.GetScoreUpEffectValue(/* … */);
        // cmp w0, w8

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private void SetSkillScoreUpLimitNotice(bool isActive, int scoreUpRateLimit)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w21 != 0) goto B9;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w21 == 0) goto B4;

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B13;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B16:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(CardViewDataBase cardViewData)
    {
        if (x1 == 0) goto B8;
        CardSkillInfo.SetupInternal(/* … */);
        CardSkillInfo.IsOverSkillScoreUpLimit(/* … */);
        TailCall(Sekai.CardSkillInfo.SetSkillScoreUpLimitNotice);

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterCard masterCard, bool isShowSkillMax = false, bool isTrained = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w20 == 0) goto B6;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CardUtility.GetSkillLvMax(/* … */);
        goto B13;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CardUtility.GetCurrentSkillLevel(/* … */);

    B13:
        CardSkillInfo.SetupInternal(/* … */);
        TailCall(Sekai.CardSkillInfo.SetSkillScoreUpLimitNotice);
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
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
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
