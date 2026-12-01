// Sekai.UIPartsDifficultyReadyInfo
namespace Sekai;

class UIPartsDifficultyReadyInfo
{
    public UIPartsDifficultyReadyInfo()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(UIPartsDifficultyReadyInfo.ReadyType ready)
    {
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B59:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B16;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B4;
        if (w19 != 0) goto B19;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        WordingManager.Get(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B21;
        CallIndirect(x9);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B67;
        CallIndirect(x9);
        goto B14;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B20;
        CallIndirect(x9);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        goto B14;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B22;
        CallIndirect(x9);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        CallIndirect(x9);

    B14:
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 != 0) goto B18;

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B50;

    B20:
        UnresolvedCall();
        goto B50;

    B21:
        UnresolvedCall();
        goto B50;

    B22:
        UnresolvedCall();
        goto B50;

    B23:
        UnresolvedCall();
        goto B50;

    B67:
        UnresolvedCall();
        goto B50;

    B68:
        UnresolvedCall();
        goto B50;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B74;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogException(/* … */);
        goto B14;

    B49:
        UnresolvedCall();
        UnresolvedCall();

    B50:
        goto B51;

    B51:
        goto B53;
        UnresolvedCall();

    B53:
        // cmp w1, w8
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        goto B14;

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B5:
        UnresolvedCall();
    }

}
