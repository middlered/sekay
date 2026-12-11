// Sekai.CustomProfileCheckSaveDialog
namespace Sekai;

class CustomProfileCheckSaveDialog
{
    public CustomProfileCheckSaveDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.AwakeProcess(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        CP.SystemUtility.SafeCallback(/* … */);
        TailJumpIndirect(x2);
    }

    protected override void OnFinishCloseAnimationCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

}
