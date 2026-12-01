// Sekai.Mysekai.MysekaiHomeSiteEditButton
namespace Sekai.Mysekai;

class MysekaiHomeSiteEditButton
{
    public MysekaiHomeSiteEditButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnChangedVisitingCharacterFromGateStatus(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        if (x0 == 0) goto B7;
        // cmp w8, #2
        TailCall(Sekai.UI.CustomImage.SetActive);

    B7:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B4:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void SetEnable(bool enable)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(bool isActive, Action onClick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        Mysekai.MysekaiCustomButton.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableEdit;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.GameStateManager.HasContext(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w21 == 0) goto B12;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B15:
        UnresolvedCall();
    }

    public MysekaiCustomButton get_Button()
    {
        return Result();
    }

}
