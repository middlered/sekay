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
        // cmp w20, #4
        if (ArmCondition.HI) goto B14;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B45;
        SupportContactGameSystem.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactGameSystem.Initialize(/* … */);
        if (x0 != 0) goto B42;
        goto B45;

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B38;
        goto B39;
        if (x0 == 0) goto B45;
        SupportContactPaidItem.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactPaidItem.Initialize(/* … */);
        if (x0 != 0) goto B42;
        goto B45;
        if (x0 == 0) goto B45;
        SupportContactOpinion.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactOpinion.Initialize(/* … */);
        if (x0 != 0) goto B42;
        goto B45;
        if (x0 == 0) goto B45;
        SupportContactInherit.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactInherit.Initialize(/* … */);
        if (x0 != 0) goto B42;
        goto B45;
        if (x0 == 0) goto B45;
        SupportContactMessage.Show(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        SupportContactMessage.Initialize(/* … */);
        if (x0 != 0) goto B42;
        goto B45;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B36:
        if (w8 == 0) goto B17;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B45;

    B42:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UnityEngine.Canvas.ForceUpdateCanvases(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.UI.ScrollRect.set_verticalNormalizedPosition(/* … */);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        return;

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
