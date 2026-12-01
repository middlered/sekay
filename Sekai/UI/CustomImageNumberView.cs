// Sekai.UI.CustomImageNumberView
namespace Sekai.UI;

class CustomImageNumberView
{
    public CustomImageNumberView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B5:
        // cmp w22, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x8 == 0) goto B13;
        // cmp w22, w9
        if (ArmCondition.HS) goto B15;
        if (x9 == 0) goto B13;
        if (w10 == 0) goto B15;
        if (x0 == 0) goto B13;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 != 0) goto B5;

    B13:
        UnresolvedCall();

    B14:
        TailCall(Sekai.UI.CustomImageNumberView.UpdateNumber);

    B15:
        UnresolvedCall();
    }

    public override void UpdateNumber(int number)
    {
        TailCall(Sekai.UI.CustomImageNumberView.UpdateNumber);
    }

    public void UpdateNumber(long number)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B69;
        // cmp w21, #1
        if (ArmCondition.MI) goto B68;
        goto B7;

    B6:
        // cmp w21, #0
        if (ArmCondition.LE) goto B68;

    B7:
        if (x8 == 0) goto B69;
        // cmp w21, w9
        if (ArmCondition.HS) goto B72;
        if (x9 == 0) goto B69;
        // cmp w10, w11
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B69;
        // cmp w21, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        // cmp x20, #0
        CallIndirect(x9);
        if (x20 == 0) goto B18;
        if (x8 != 0) goto B19;
        goto B69;

    B18:
        // fcmp s0, #0.0
        if (x8 == 0) goto B69;

    B19:
        // cmp w21, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B6;
        if (x8 == 0) goto B69;
        // cmp w21, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B28:
        if (x8 == 0) goto B69;
        if (w9 == 0) goto B72;
        if (x9 == 0) goto B69;
        if (w10 == 0) goto B72;
        if (x0 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B69;
        if (w9 == 0) goto B72;
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        if (x8 == 0) goto B69;
        if (w9 == 0) goto B72;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B46;
        if (x8 == 0) goto B69;
        if (w9 == 0) goto B72;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        UnityEngine.GameObject.SetActive(/* … */);

    B46:
        if (x8 == 0) goto B69;
        goto B50;

    B49:
        if (x8 == 0) goto B69;

    B50:
        // cmp w20, w9
        if (ArmCondition.GE) goto B68;
        // cmp w20, w9
        if (ArmCondition.HS) goto B72;
        if (x9 == 0) goto B69;
        if (w10 == 0) goto B72;
        if (x0 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B69;
        // cmp w20, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        if (x8 == 0) goto B69;
        // cmp w20, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        // fcmp s8, #0.0
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B49;
        if (x8 == 0) goto B69;
        // cmp w20, w9
        if (ArmCondition.HS) goto B72;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        // fcmp s8, #0.0
        UnityEngine.GameObject.SetActive(/* … */);
        goto B49;

    B68:
        return;

    B69:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

}
