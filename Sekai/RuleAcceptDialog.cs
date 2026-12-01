// Sekai.RuleAcceptDialog
namespace Sekai;

class RuleAcceptDialog
{
    public RuleAcceptDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private string GetBodyMessageWordingKey(AgreementRuleType ruleType, bool isUpdated)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (w20 == 0) goto B6;
        if (ArmCondition.EQ) goto B9;
        if (w19 != 0) goto B10;
        return Result();

    B6:
        if (ArmCondition.EQ) goto B14;
        if (w19 != 0) goto B12;
        return Result();

    B9:
        return Result();

    B14:
        return Result();

    B10:
        goto B13;

    B12:

    B13:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);
        return Result();
    }

    private string GetNegativeButtonWordingKey(AgreementRuleType ruleType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B5;
        if (w19 != 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);
        return Result();
    }

    private string GetPositiveButtonWordingKey(AgreementRuleType ruleType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B5;
        if (w19 != 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);
        return Result();
    }

    private string GetTitleWordingKey(AgreementRuleType ruleType, bool isUpdated)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (w20 == 0) goto B6;
        if (ArmCondition.EQ) goto B9;
        if (w19 == 0) goto B8;
        goto B11;

    B6:
        if (ArmCondition.EQ) goto B9;
        if (w19 != 0) goto B10;

    B8:
        return Result();

    B9:
        return Result();

    B10:

    B11:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);
        return Result();
    }

    private void OnClickTelecommunicationsBusinessLaw()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.NotationDialog.SetStartTabIndex);

    B8:
        UnresolvedCall();
    }

    private void OnClickTermsOfService()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.NotationDialog.SetStartTabIndex);

    B8:
        UnresolvedCall();
    }

    public void Setup(RuleAgreements ruleAgreements)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        _ = RuleAgreements.RuleType;
        // cmp w8, #0
        RuleAcceptDialog.GetBodyMessageWordingKey(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        _ = RuleAgreements.RuleType;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B9;
        if (w21 != 0) goto B10;
        goto B11;

    B9:
        goto B11;

    B10:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);

    B11:
        if (x22 == 0) goto B28;
        UnresolvedCall();
        _ = RuleAgreements.RuleType;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B17;
        if (w21 != 0) goto B18;
        goto B19;

    B17:
        goto B19;

    B18:
        UnresolvedCall();
        <PrivateImplementationDetails>.ThrowSwitchExpressionException(/* … */);

    B19:
        if (x22 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        _ = RuleAgreements.RuleType;
        if (x21 == 0) goto B28;
        // cmp w0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        _ = RuleAgreements.RuleType;
        if (x21 == 0) goto B28;
        // cmp w0, #1
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void UpdateWordingText()
    {
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.UpdateWordingText(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.UpdateWordingText);

    B4:
        UnresolvedCall();
    }

}
