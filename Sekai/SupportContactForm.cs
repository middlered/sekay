// Sekai.SupportContactForm
namespace Sekai;

class SupportContactForm
{
    public SupportContactForm()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(SupportContactForm.Type type, Action<string, string> onReadySendMail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B45;
        SupportContactGameSystem.Hide(/* … */);
        if (x0 == 0) goto B45;
        SupportContactPaidItem.Hide(/* … */);
        if (x0 == 0) goto B45;
        SupportContactOpinion.Hide(/* … */);
        if (x0 == 0) goto B45;
        SupportContactInherit.Hide(/* … */);
        if (x0 == 0) goto B45;
        SupportContactMessage.Hide(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.RectTransform.sizeDelta;
        // cmp w20, #1
        if (ArmCondition.LE) goto B50;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B27;
        // cmp w20, #4
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B45;
        SupportContactMessage.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactMessage.Initialize(/* … */);
        if (x0 != 0) goto B54;
        goto B45;

    B50:
        if (w20 == 0) goto B31;
        // cmp w20, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B45;
        SupportContactPaidItem.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactPaidItem.Initialize(/* … */);
        if (x0 != 0) goto B54;
        goto B45;

    B23:
        if (x0 == 0) goto B45;
        SupportContactOpinion.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactOpinion.Initialize(/* … */);
        if (x0 != 0) goto B54;
        goto B45;

    B27:
        if (x0 == 0) goto B45;
        SupportContactInherit.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactInherit.Initialize(/* … */);
        if (x0 != 0) goto B54;
        goto B45;

    B31:
        if (x0 == 0) goto B45;
        SupportContactGameSystem.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactGameSystem.Initialize(/* … */);
        if (x0 != 0) goto B54;
        goto B45;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B36:
        if (w8 == 0) goto B17;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B45;

    B54:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        return;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B45:
        UnresolvedCall();
    }

    private void OnSucceededValidation(string pageTitle, string contents)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x4);

    B2:
        return;
    }

}
