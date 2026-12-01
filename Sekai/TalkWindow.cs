// Sekai.TalkWindow
namespace Sekai;

class TalkWindow
{
    public TalkWindow()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ActiveAutoObject(bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B61;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B27;
        CallIndirect(x9);
        CallIndirect(x9);

    B12:
        return;

    B61:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B32;
        CallIndirect(x9);
        goto B12;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B55;

    B22:
        UnresolvedCall();
        goto B55;

    B23:
        UnresolvedCall();
        goto B55;

    B24:
        UnresolvedCall();
        goto B55;

    B25:
        UnresolvedCall();
        goto B55;

    B26:
        UnresolvedCall();
        goto B55;

    B27:
        UnresolvedCall();
        goto B55;

    B28:
        UnresolvedCall();
        goto B55;

    B29:
        UnresolvedCall();
        goto B55;

    B30:
        UnresolvedCall();
        goto B55;

    B31:
        UnresolvedCall();
        goto B55;

    B32:
        UnresolvedCall();
        goto B55;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogException(/* … */);
        return;

    B54:
        UnresolvedCall();
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AddLog(int characterId, string displayName, string words, string voieceId, int bookmarkSequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B19;
        goto B11;

    B7:
        if (x0 == 0) goto B19;
        goto B12;

    B9:
        if (x0 == 0) goto B19;

    B11:

    B12:
        CallIndirect(x9);
        TalkWindow.UpdateNameOutline(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B14:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x23 == 0) goto B19;
        TailCall(Sekai.TalkLogWindowDialog.AddLog);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TalkWindow.PlayActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public string GetVisibleWords()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void Init(TalkWindow.DisplayType initializeDisplayType = (TalkWindow.DisplayType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        TalkWindow.UpdateWordsOutline(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        TalkWindow.ActiveAutoObject(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private bool IsEndShowWords()
    {
        if (x8 == 0) goto B2;
        // cmp w9, w8
        return Result();

    B2:
        return Result();
    }

    public void OnClick()
    {
        if (x1 == 0) goto B2;
        // cmp w8, w9
        if (ArmCondition.LE) goto B7;

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TalkWindow.Close(/* … */);

    B5:
        CP.SystemUtility.StopCoroutine(/* … */);
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B7:
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        TalkWindow.UpdateWordsOutline(/* … */);
        if (x8 == 0) goto B11;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void OnClickStopAuto()
    {
        TailCall(CP.SystemUtility.SafeCallback);
    }

    private void OnCompleteClose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        TailCall(Sekai.TalkWindow.UpdateWordsOutline);

    B6:
        UnresolvedCall();
    }

    private void OnCompleteOpen()
    {
        TalkWindow.SetupClickRange(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);
    }

    private void OnUpdateCanvasA(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void Open()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TalkWindow.PlayActive(/* … */);
        return;
    }

    public void Play()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TalkWindow.PlayActive(/* … */);
        return;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.TalkWindow.PlayWords);

    B9:
        UnresolvedCall();
    }

    private void PlayActive(float targetAlpha, float duration = 0.15, Action onComplete)
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<TalkWindow.<>c__DisplayClass105_0>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B11:
        UnresolvedCall();
    }

    private void PlayWords(bool startFirst = true)
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<TalkWindow.<ShowWords>d__95>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    public void RefreshMode(ScenarioPlayerData playerData)
    {
        if (x1 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        TalkWindow.ActiveAutoObject(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;
        goto B21;

    B17:
        TalkWindow.ActiveAutoObject(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;

    B18:
        if (w9 != 0) goto B21;
        if (x9 != 0) goto B21;
        TalkWindow.PlayWords(/* … */);

    B21:
        TalkWindow.ActiveAutoObject(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        if (ArmCondition.LE) goto B12;

    B11:
        TailCall(Sekai.TalkWindow.OnClick);

    B12:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetActiveClickCollider(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetAutoMode(bool activeAutoMode)
    {
        if ((w1 & (1UL << 0)) == 0) goto B9;
        TalkWindow.ActiveAutoObject(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        goto B6;

    B9:
        TalkWindow.ActiveAutoObject(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B4:
        if (w8 != 0) goto B6;
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        TailCall(Sekai.TalkWindow.PlayWords);
    }

    public void SetLabel(string label, bool outLine = true)
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (w20 == 0) goto B3;
        TailCall(Sekai.TalkWindow.UpdateNameOutline);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetRefTalkLogWindow(TalkLogWindowDialog talkLogWindow)
    {
        TailCall(Unresolved);
    }

    public void SetSkipMode(bool activeSkipMode)
    {
        TalkWindow.ActiveAutoObject(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B3;
        // cmp w9, w8
        if (ArmCondition.LE) goto B4;

    B3:
        TailCall(Sekai.TalkWindow.OnClick);

    B4:
        return;
    }

    public void SetText(string text, bool outLine = true)
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (w20 == 0) goto B3;
        TailCall(Sekai.TalkWindow.UpdateWordsOutline);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetVisible(bool isVisible)
    {
        // cmp w1, #0
        if (x0 == 0) goto B10;
        _ = UnityEngine.CanvasGroup.alpha;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s8, s0
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B5;
        return;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        TailCall(Sekai.TalkWindow.PlayActive);

    B8:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B10:
        UnresolvedCall();
    }

    private void SetVisibleWords(int length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B48;
        if (x21 == 0) goto B48;
        if (w8 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B10;

    B55:

    B7:

    B9:
        // cmp x22, x8
        if (ArmCondition.GE) goto B40;

    B10:
        if (x8 == 0) goto B48;
        // cmp x22, x9
        if (ArmCondition.HS) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x8 == 0) goto B48;
        // cmp w1, w10
        if (ArmCondition.HS) goto B51;
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x22, x23
        if (ArmCondition.GE) goto B60;
        if (x8 == 0) goto B48;
        if (x20 == 0) goto B50;
        // cmp w27, w9
        if (ArmCondition.HS) goto B51;
        // cmp x9, x26
        if (ArmCondition.LS) goto B51;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B51;
        // cmp x11, x9
        if (ArmCondition.HS) goto B51;
        // cmp w10, #2
        if (ArmCondition.EQ) goto B51;
        // cmp x11, x9
        if (ArmCondition.HS) goto B51;
        // cmp w10, #3
        if (ArmCondition.EQ) goto B51;
        // cmp x10, x9
        if (ArmCondition.HS) goto B51;
        goto B7;

    B60:
        if (x20 == 0) goto B67;
        if (w8 == 0) goto B63;
        // cmp w26, w8
        if (ArmCondition.HS) goto B51;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B51;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B51;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B51;
        goto B55;

    B63:
        UnresolvedCall();
        // cmp x8, x27
        if (ArmCondition.LS) goto B51;
        // cmp x9, x8
        if (ArmCondition.HS) goto B51;
        // cmp x9, x8
        if (ArmCondition.HS) goto B51;
        // cmp x9, x8
        if (ArmCondition.HS) goto B51;
        goto B55;

    B40:
        if (x8 == 0) goto B48;

    B42:
        // cmp w20, w9
        if (ArmCondition.GE) goto B49;
        if (x0 == 0) goto B48;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x8 == 0) goto B48;
        // cmp w20, w9
        if (ArmCondition.HS) goto B51;
        if (x0 == 0) goto B48;
        CallIndirect(x9);
        if (x8 != 0) goto B42;

    B48:
        UnresolvedCall();

    B49:
        return;

    B50:
        // cmp w26, w9
        if (ArmCondition.LO) goto B48;

    B51:
        UnresolvedCall();

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetWindowAlpha(float alpha)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void SetWordsInfo(int characterId, string displayName, string words, string voieceId, int bookmarkSequenceId, TalkWindow.EmotionType emotionType, Action onFinishedEvent, Action<int, bool> onVisibleOneLetterEvent, Action<int, bool> onCallHalfLetterEvent, bool enableAutoClose = false)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.TalkWindow.AddLog);
    }

    private void SetupClickRange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void SetupView(TalkWindow.DisplayType targetDisplayType)
    {
        return;
    }

    public Tweener ShakeWindow(float duration)
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOShakeAnchorPos);
    }

    private IEnumerator ShowWords(bool startFirst = true)
    {
        // Generated implementations: 6, 1476 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<TalkWindow.<ShowWords>d__95>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void UpdateMeshInfoCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x23 == 0) goto B20;
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;

    B8:
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B8;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B13;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        System.Array.Copy(/* … */);
        // cmp w20, w8
        if (ArmCondition.GE) goto B19;

    B13:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B20;
        if (x21 == 0) goto B20;
        // cmp w8, w4
        if (ArmCondition.GE) goto B12;
        UnresolvedCall();
        if (x0 != 0) goto B21;

    B20:
        UnresolvedCall();

    B19:
        return;
    }

    private void UpdateNameOutline()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x19 == 0) goto B9;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void UpdateWordsOutline()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x19 == 0) goto B9;
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public TalkWindow.CheckAutoModeTalkNextHandler get_CheckAutoModeTalkNext()
    {
        return Result();
    }

    public TalkWindow.DisplayType get_CurrentDisplayType()
    {
        return Result();
    }

    public bool get_IsAutoMode()
    {
        return Result();
    }

    public bool get_IsFinishVoice()
    {
        return Result();
    }

    public bool get_IsLocalDebug()
    {
        return Result();
    }

    public bool get_IsOpen()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsPause()
    {
        return Result();
    }

    public bool get_IsSkipMode()
    {
        return Result();
    }

    public Action get_OnEndShowWords()
    {
        return Result();
    }

    public Action get_OnStopAuto()
    {
        return Result();
    }

    public int get_TapCount()
    {
        return Result();
    }

    public string get_Words()
    {
        return Result();
    }

    public void set_CheckAutoModeTalkNext(TalkWindow.CheckAutoModeTalkNextHandler value)
    {
        TailCall(Unresolved);
    }

    public void set_IsAutoMode(bool value)
    {
        return;
    }

    public void set_IsFinishVoice(bool value)
    {
        return;
    }

    public void set_IsLocalDebug(bool value)
    {
        return;
    }

    public void set_IsPause(bool value)
    {
        return;
    }

    public void set_IsSkipMode(bool value)
    {
        return;
    }

    public void set_OnEndShowWords(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnStopAuto(Action value)
    {
        TailCall(Unresolved);
    }

}
