// Sekai.UIPartsSpectrumAnalyzer
namespace Sekai;

class UIPartsSpectrumAnalyzer
{
    public UIPartsSpectrumAnalyzer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B4;
        TailCall(Sekai.UIPartsSpectrumAnalyzer.SetupSpectrumView);

    B4:
        return;
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        TailCall(Sekai.UIPartsSpectrumAnalyzer.SetupSpectrumView);
    }

    private void Pause()
    {
        TailCall(Sekai.UIPartsSpectrumAnalyzer.SetupSpectrumView);
    }

    private void Reset()
    {
        TailCall(Sekai.UIPartsSpectrumAnalyzer.SetupSpectrumView);
    }

    public void SetUseInGameBGM(bool useInGameBGM)
    {
        return;
    }

    private void SetupSpectrumView(Vector3 scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

    B20:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w20 & (1UL << 0)) == 0) goto B78;
        if (x0 == 0) goto B38;
        _ = SoundManager.IsPausedIngameBGM;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w22 & (1UL << 0)) != 0) goto B80;

    B76:
        if (x0 == 0) goto B38;
        _ = SoundManager.IsPlayingBGM;
        if (w20 == 0) goto B82;

    B5:
        goto B27;

    B78:
        if (x0 == 0) goto B38;
        _ = SoundManager.IsPausedBGM;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w22 & (1UL << 0)) == 0) goto B76;

    B80:
        if (x0 == 0) goto B38;
        _ = SoundManager.IsPlayingIngameBGM;
        if ((w20 & (1UL << 0)) != 0) goto B5;

    B82:
        if ((w0 & (1UL << 0)) == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.NE) goto B86;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B92;
        BGMPlayer.GetIngameSpectrumLevels(/* … */);
        goto B89;

    B26:

    B27:
        TailCall(Sekai.UIPartsSpectrumAnalyzer.SetupSpectrumView);

    B86:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if (x0 == 0) goto B93;
        BGMPlayer.GetSpectrumLevels(/* … */);

    B89:
        if (x0 == 0) goto B28;
        goto B68;

    B12:
        if (x0 == 0) goto B28;

    B68:
        // cmp w20, w8
        if (ArmCondition.GE) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B30;
        if (x21 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B71;
        if (x21 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B12;

    B71:
        UnresolvedCall();
        // fcmp s0, s10
        if (x21 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B12;

    B28:
        UnresolvedCall();
        goto B65;

    B29:
        UnresolvedCall();
        goto B65;

    B30:
        UnresolvedCall();
        goto B65;

    B31:
        UnresolvedCall();
        goto B65;

    B32:
        UnresolvedCall();
        goto B65;

    B33:
        UnresolvedCall();
        goto B65;

    B34:
        UnresolvedCall();
        goto B65;

    B35:
        UnresolvedCall();
        goto B65;

    B36:
        UnresolvedCall();
        goto B65;

    B37:
        UnresolvedCall();
        goto B65;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        goto B65;

    B40:
        UnresolvedCall();
        goto B65;

    B92:
        UnresolvedCall();
        goto B65;

    B93:
        UnresolvedCall();
        goto B65;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        CP.LogUtility.LogException(/* … */);
        UnityEngine.Behaviour.set_enabled(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
    }

}
