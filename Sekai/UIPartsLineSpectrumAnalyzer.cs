// Sekai.UIPartsLineSpectrumAnalyzer
namespace Sekai;

class UIPartsLineSpectrumAnalyzer
{
    public UIPartsLineSpectrumAnalyzer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UIPartsLineSpectrumAnalyzer.Reset(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.LineRenderer.set_positionCount(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        TailCall(Sekai.UIPartsLineSpectrumAnalyzer.Reset);
    }

    private void OnEnable()
    {
        return;
    }

    private void Reset()
    {
        if (x0 == 0) goto B7;

    B2:
        _ = UnityEngine.LineRenderer.positionCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x22 == 0) goto B7;
        UnityEngine.LineRenderer.SetPosition(/* … */);
        if (x0 != 0) goto B2;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B102;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B102;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        _ = SoundManager.IsPlayingBGM;
        if ((w0 & (1UL << 0)) == 0) goto B97;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B55;
        if (x0 == 0) goto B56;
        BGMPlayer.GetSpectrumLevels(/* … */);
        if (x0 == 0) goto B57;
        UnityEngine.LineRenderer.set_widthMultiplier(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.LineRenderer.positionCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B102;
        if (x0 == 0) goto B45;
        UnityEngine.LineRenderer.GetPosition(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.LineRenderer.positionCount;
        if (w8 == 0) goto B20;
        if (x0 == 0) goto B49;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B48;
        _ = UnityEngine.LineRenderer.positionCount;
        goto B22;

    B97:
        TailCall(Sekai.UIPartsLineSpectrumAnalyzer.Reset);

    B20:
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.sizeDelta;

    B22:
        if (x0 == 0) goto B44;
        UnityEngine.LineRenderer.SetPosition(/* … */);
        if (x0 == 0) goto B42;

    B98:
        _ = UnityEngine.LineRenderer.positionCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B102;
        if (x0 == 0) goto B45;
        UnityEngine.LineRenderer.GetPosition(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.LineRenderer.positionCount;
        // cmp w20, w8
        if (ArmCondition.GE) goto B33;
        if (x8 == 0) goto B53;
        // cmp w9, w10
        if (ArmCondition.HS) goto B51;
        UnresolvedCall();
        // fcmp s0, s12
        // fcmp s0, s2
        if (x0 == 0) goto B52;
        _ = UnityEngine.RectTransform.sizeDelta;
        // tst w24, #1

    B33:
        if (x0 == 0) goto B46;
        _ = UnityEngine.LineRenderer.positionCount;
        // cmp w20, w8
        if (ArmCondition.NE) goto B37;
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.sizeDelta;
        goto B40;

    B37:
        if (x0 == 0) goto B49;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B48;
        _ = UnityEngine.LineRenderer.positionCount;

    B40:
        if (x0 == 0) goto B44;
        UnityEngine.LineRenderer.SetPosition(/* … */);
        if (x0 != 0) goto B98;

    B42:
        UnresolvedCall();
        goto B93;

    B102:
        return;

    B44:
        UnresolvedCall();
        goto B93;

    B45:
        UnresolvedCall();
        goto B93;

    B46:
        UnresolvedCall();
        goto B93;

    B47:
        UnresolvedCall();
        goto B93;

    B48:
        UnresolvedCall();
        goto B93;

    B49:
        UnresolvedCall();
        goto B93;

    B50:
        UnresolvedCall();
        goto B93;

    B51:
        UnresolvedCall();
        goto B93;

    B52:
        UnresolvedCall();
        goto B93;

    B53:
        UnresolvedCall();
        goto B93;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B93;

    B56:
        UnresolvedCall();
        goto B93;

    B57:
        UnresolvedCall();
        goto B93;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        CP.LogUtility.LogException(/* … */);
        TailCall(UnityEngine.Behaviour.set_enabled);

    B92:
        UnresolvedCall();
        UnresolvedCall();

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
    }

}
