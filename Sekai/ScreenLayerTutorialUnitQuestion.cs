// Sekai.ScreenLayerTutorialUnitQuestion
namespace Sekai;

class ScreenLayerTutorialUnitQuestion
{
    public ScreenLayerTutorialUnitQuestion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayer.Awake(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B10;
        SubScreenStudio.Disable(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void FinalAnimation()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.HI) goto B4;
        UnityEngine.Resources.Load<object>(/* … */);
        goto B5;

    B4:

    B5:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B16;
        TutorialUnitQuestionCenter.FinalAnimation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        if (x20 == 0) goto B16;
        AssetManager.LoadAssetBundleAsync(/* … */);
        AssetBundleNames.GetUnitBackgroundFileName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        TailJumpIndirect(x5);

    B16:
        UnresolvedCall();
    }

    private string GetTextTutorialFileName(string index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x20 == 0) goto B4;
        System.Text.StringBuilder.Append(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        TutorialUnitQuestionTitle.Initialize(/* … */);
        if (x0 == 0) goto B18;
        TutorialUnitQuestionCenter.Initialize(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        TutorialUnitQuestionIcon.Initialize(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B18;
        TutorialUnitQuestionAnim.Initialize(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UnitType LotteryUnit(UnitType finalSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.GE) goto B20;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        if (x19 == 0) goto B24;
        UnresolvedCall();
        goto B5;

    B17:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x19 == 0) goto B26;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B21;

    B20:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void NextQuestion()
    {
        ScreenLayerTutorialUnitQuestion.Reset(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.<NextQuestionAnimation>d__24>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    private IEnumerator NextQuestionAnimation()
    {
        // Generated implementations: 7, 1544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.<NextQuestionAnimation>d__24>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickIcon(TutorialUnitQuestionIcon target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        if (x0 == 0) goto B23;
        TutorialUnitQuestionTitle.Hide(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B22;
        TutorialUnitQuestionIcon.set_TapEnable(/* … */);
        TutorialUnitQuestionIcon.FadeLine(/* … */);
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        TutorialUnitQuestionIcon.FadeQuestion(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B23;
        TutorialUnitQuestionIcon.StartDecision(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlaySEOneShot(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickNextButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ChangeUIScreen(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.TutorialManager.ChangeSeq);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.SubScreenStudio.FadeOut);

    B5:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B3;
        SubScreenStudio.Disable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.SubScreenStudio.Destroy);

    B3:
        UnresolvedCall();
    }

    private void OnFinishDesideAnimation(TutorialUnitQuestionIcon target)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B24;
        TutorialUnitQuestionIcon.FadeIcon(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x20 == 0) goto B25;
        if (x21 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x9 == 0) goto B25;
        // cmp w8, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B25;
        TutorialUnitQuestionCenter.ChangeUnit(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.position;
        TutorialUnitQuestionIcon.EmitDecideEffect(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        goto B23;

    B21:
        ScreenLayerTutorialUnitQuestion.LotteryUnit(/* … */);
        if (x0 == 0) goto B25;
        TutorialUnitQuestionCenter.ChangeUnit(/* … */);
        ScreenLayerTutorialUnitQuestion.FinalAnimation(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishFinalAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenLayerTutorialUnitSelect.Setup);

    B9:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.<StartAnimation>d__22>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B95;
        SubScreenStudio.Enable(/* … */);
        if (x0 == 0) goto B95;
        CallIndirect(x9);
        if (x8 == 0) goto B95;
        if (x0 == 0) goto B95;
        ScenarioStudioCamera.AttachBlur(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B95;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.QuestionData>(/* … */);
        if (x21 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x24 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x22 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.QuestionData>(/* … */);
        if (x21 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x24 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x22 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.QuestionData>(/* … */);
        if (x21 == 0) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x25 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x23 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x24 == 0) goto B95;
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x22 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        UnresolvedCall();
        if (x0 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B95;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        ScreenLayerTutorialUnitQuestion.Initialize(/* … */);
        if (x0 == 0) goto B95;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B80:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if ((w9 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B85;
        goto B86;

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B86;

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B96;
        TutorialUnitQuestionIcon.Setup(/* … */);
        goto B80;

    B88:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B89:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B95;
        ScreenManager.ActiveArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B95;
        SoundManager.PlayBGM(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B95;
        ScreenManager.WhiteIn(/* … */);
        return;

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        goto B106;
        goto B106;

    B106:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B89;
        UnresolvedCall();

    B109:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        SubScreenStudio.FadeIn(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetUnitBackgroundAssetBundleName(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B7:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void Reset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        TutorialUnitQuestionTitle.Initialize(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        TutorialUnitQuestionIcon.Initialize(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator StartAnimation()
    {
        // Generated implementations: 8, 1816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<ScreenLayerTutorialUnitQuestion.<StartAnimation>d__22>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

}
