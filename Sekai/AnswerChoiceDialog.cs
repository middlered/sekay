// Sekai.AnswerChoiceDialog
namespace Sekai;

class AnswerChoiceDialog
{
    public AnswerChoiceDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void AnswerAt(int answerIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnClick(int answerIndex)
    {
        TailCall(Sekai.AnswerChoiceDialog.AnswerAt);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        return;
    }

    public void Setup(string[] answers, Action<int> onAnswer)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;
        if (x8 == 0) goto B20;
        // cmp x21, x8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

    public Action<int> get_OnAnswer()
    {
        return Result();
    }

    public int get_SelectableAnswerCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public void set_OnAnswer(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
