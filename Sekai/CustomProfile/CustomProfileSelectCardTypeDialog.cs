// Sekai.CustomProfile.CustomProfileSelectCardTypeDialog
namespace Sekai.CustomProfile;

class CustomProfileSelectCardTypeDialog
{
    public CustomProfileSelectCardTypeDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 4, 768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.DeckCardView.SetActiveFrameMask);

    B12:
        UnresolvedCall();
    }

    private void OnChangeSelectType(CardMemberType type)
    {
        if (x0 == 0) goto B6;
        // cmp w1, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #2
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #1
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        // cmp w19, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    protected override void OnClickCancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickCancel(/* … */);
        if (x8 == 0) goto B4;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (x8 == 0) goto B4;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void OnToggleValueChanged(CustomToggle toggle, bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B2:
        if (x22 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 != 0) goto B13;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B2;

    B9:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B16;

    B13:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Refresh(int cardId, bool useAfterSpecialTrainig)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetCard(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CardViewDataBase>(/* … */);
        if (x21 == 0) goto B8;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B8;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        TailCall(Sekai.CustomProfile.CustomProfileSelectCardTypeDialog.OnChangeSelectType);

    B8:
        UnresolvedCall();
    }

    public Action<CardMemberType, bool> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<CardMemberType, bool> value)
    {
        TailCall(Unresolved);
    }

}
