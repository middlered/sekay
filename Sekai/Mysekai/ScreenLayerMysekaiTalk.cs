// Sekai.Mysekai.ScreenLayerMysekaiTalk
namespace Sekai.Mysekai;

class ScreenLayerMysekaiTalk
{
    public ScreenLayerMysekaiTalk()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Scenario.ScenarioPlayerData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void AutoHideUIInScreenShotMode()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.SetUIInScreenShotMode);
    }

    private Character2DModel[] CreateAllCharacter2DModelList(MasterMysekaiCharacterTalk masterMysekaiTalk)
    {
        // Generated implementations: 1, 116 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B141;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId(/* … */);
        if (x0 == 0) goto B141;
        if (x9 == 0) goto B192;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B194;
        if (ArmCondition.NE) goto B8;

    B192:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B13;
        goto B132;

    B194:
        CallIndirect(x9);
        if (x0 == 0) goto B132;

    B13:
        goto B17;

    B14:
        if (w8 == 0) goto B46;

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        if (x21 == 0) goto B132;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x21 == 0) goto B134;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B190;

    B30:

    B190:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiTalk.<>c__DisplayClass47_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B135;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x22 == 0) goto B136;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B133;
        MasterDataManager.GetAllMasterCharacter2D(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x19 == 0) goto B137;
        UnresolvedCall();
        goto B16;

    B37:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B46:
        UnresolvedCall();
        goto B15;

    B47:
        if (x22 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x21 != 0) goto B146;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B58;
        if (w20 != 0) goto B131;

    B58:
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiCharacterTalkConditions(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B129;
        if (x20 == 0) goto B141;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if (x0 == 0) goto B138;
        goto B69;

    B68:
        if (x20 == 0) goto B138;

    B69:
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B117;
        if (x20 == 0) goto B140;
        if (x9 == 0) goto B81;

    B79:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B79;

    B81:
        UnresolvedCall();
        goto B83;

    B82:

    B83:
        CallIndirect(x8);
        if (x0 == 0) goto B139;
        // cmp w8, #2
        if (ArmCondition.NE) goto B68;
        ApiData.MasterMysekaiCharacterTalkCondition.GetMasterFixture(/* … */);
        if (x0 == 0) goto B68;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B142;
        MasterDataManager.GetMasterMysekaiFixtureCharacter2ds(/* … */);
        if (x0 == 0) goto B143;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B89:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if ((w9 & (1UL << 0)) != 0) goto B195;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B94;
        goto B95;

    B195:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B105;
        if (x0 == 0) goto B106;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B89;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x19 == 0) goto B107;
        UnresolvedCall();
        goto B89;

    B100:

    B101:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B144;
        // cmp w21, #7
        if (ArmCondition.EQ) goto B68;
        if (w21 == 0) goto B68;
        goto B118;

    B105:
        UnresolvedCall();
        goto B145;

    B106:
        UnresolvedCall();
        goto B145;

    B107:
        UnresolvedCall();
        goto B145;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;
        goto B196;

    B196:
        // cmp w1, #1
        if (ArmCondition.NE) goto B198;
        UnresolvedCall();
        UnresolvedCall();
        goto B101;

    B117:

    B118:
        if (x20 == 0) goto B126;

    B119:
        if (x9 == 0) goto B123;

    B121:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B124;
        if (ArmCondition.NE) goto B121;

    B123:
        UnresolvedCall();
        goto B125;

    B124:

    B125:
        CallIndirect(x8);

    B126:
        if (x0 != 0) goto B197;
        // cmp w21, #0xb
        if (ArmCondition.EQ) goto B129;
        if (w21 != 0) goto B131;

    B129:
        if (x19 == 0) goto B141;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B131:
        return Result();

    B132:
        UnresolvedCall();
        goto B145;

    B133:
        UnresolvedCall();
        goto B145;

    B134:
        UnresolvedCall();
        goto B145;

    B135:
        UnresolvedCall();
        goto B145;

    B136:
        UnresolvedCall();
        goto B145;

    B137:
        UnresolvedCall();
        goto B145;

    B138:
        UnresolvedCall();
        goto B145;

    B139:
        UnresolvedCall();
        goto B145;

    B140:
        UnresolvedCall();
        goto B145;

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        goto B145;

    B143:
        UnresolvedCall();
        goto B145;

    B144:
        UnresolvedCall();

    B145:

    B146:

    B197:
        UnresolvedCall();

    B198:
        UnresolvedCall();
        goto B164;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B163;
        goto B185;
        goto B185;
        goto B163;

    B163:

    B164:
        // cmp w20, #1
        if (ArmCondition.NE) goto B168;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B119;
        goto B126;

    B168:
        UnresolvedCall();
        goto B189;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;
        goto B185;

    B185:
        // cmp w1, #1
        if (ArmCondition.NE) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B48;
        goto B55;

    B188:
        UnresolvedCall();

    B189:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideMenuAndMenuButton(bool immediately = false)
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public void HideMenuAndShowMenuButton(bool immediately = false)
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w19, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScenarioMenu.Close);

    B4:
        UnresolvedCall();
    }

    private void HideMenuButton(bool immediately = false)
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public void HideTalkWindow()
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void InitializeMenu()
    {
        // Generated implementations: 2, 16 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<ScenarioMenu.ViewData>(/* … */);
        if (x0 == 0) goto B15;
        ScenarioMenu.Setup(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.gameObject;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.CanvasGroup.alpha;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.MI) goto B13;
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);

    B13:
        Mysekai.ScreenLayerMysekaiTalk.HideMenuAndShowMenuButton(/* … */);
        Mysekai.ScreenLayerMysekaiTalk.SetPlayersNameVisible(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.SetupOutGame);

    B15:
        UnresolvedCall();
    }

    private bool IsNextTalkIntervalEnd()
    {
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;

    B13:
        return Result();

    B14:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s1, s0
        if (ArmCondition.GE) goto B7;
        return Result();

    B7:

    B15:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsWaitClick()
    {
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;

    B4:

    B5:
        if (w8 == 0) goto B8;

    B6:
        // cmp w8, #0
        return Result();

    B16:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B8:
        return Result();

    B17:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s1, s0
        if (ArmCondition.GE) goto B11;
        goto B5;

    B11:
        goto B5;

    B12:
        UnresolvedCall();
    }

    private void KillScreenShotModeTween()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B4:
        return;
    }

    public void Label(string label)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B6:
        UnresolvedCall();
    }

    public void OnClick()
    {
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void OnClickAllSkip()
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ScreenLayerMysekaiTalk.SetAutoMode(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B6;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void OnClickAutoMode()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.SetAutoMode);

    B5:
        UnresolvedCall();
    }

    private void OnClickHideUI()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.SetHideUI);

    B5:
        UnresolvedCall();
    }

    private void OnClickScreenShotButton()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenShotUtility.CheckPermission(/* … */);
        if (w0 == 0) goto B6;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.TakeScreenShotAsync);

    B7:
        if (w8 == 0) goto B18;
        if (x19 != 0) goto B22;
        goto B19;

    B6:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialog);

    B10:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B12:
        if (w8 == 0) goto B25;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if (x19 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionAskDialog);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    protected override void OnExitStart()
    {
        ScreenLayer.OnExitStart(/* … */);
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.SetHideUI);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Mysekai.ScreenLayerMysekaiTalk.SetPlayersNameVisible(/* … */);
        TailCall(Sekai.ScreenLayer.OnExited);
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.InitializeMenu);
    }

    private void OnReceiveGestureInputInScreenShotMode(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;

    B6:
        return;

    B7:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiTalk.SetUIInScreenShotMode);
    }

    public static UniTask PlayAsyncInOutGame(MasterMysekaiCharacterTalk masterMysekaiTalk)
    {
        // Async MoveNext: 5588 bytes, 354 blocks, 145 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x3
        // Async call: Sekai.Mysekai.MysekaiUtility.GetCharacterUnitIdsFromCharacterGroupId x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.CreateAllCharacter2DModelList x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.ResetTexts x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.SetClickAreaInOutGame x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiTalk.SetupOutGameCharacterList x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine..ctor x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeInOutGameAsync x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: Sekai.ScreenManager.AddScreen x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.RemoveScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x5
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Generated implementations: 5, 5900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetTexts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    private void SetAutoMode(bool enable)
    {
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.gameObject;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScenarioMenu.Refresh);

    B6:
        UnresolvedCall();
    }

    public void SetClickAreaInOutGame(Action onClick)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetHideUI(bool isHide)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (w20 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiTalk.SetAutoMode(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiUtility.SetScreenShotMode(/* … */);
        goto B14;

    B9:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiUtility.ResetScreenShotMode(/* … */);

    B14:
        if (x8 == 0) goto B19;
        Mysekai.ScreenLayerMysekaiTalk.SetScreenShotMode(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    public void SetIsPlayingVoice(bool flag)
    {
        return;
    }

    private void SetPlayersNameVisible(bool isShow)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B33;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B33;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B21;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        Mysekai.MysekaiPlayerHUD.SetShowFlag(/* … */);
        goto B13;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        Mysekai.MysekaiPlayerHUD.SetHideFlag(/* … */);
        goto B21;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetScreenShotMode(bool isScreenShotMode)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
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

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiTalk.<>c__DisplayClass73_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w26, #1
        if (ArmCondition.NE) goto B7;
        if (x21 == 0) goto B23;
        Mysekai.EventDispatcher.Register(/* … */);
        goto B28;

    B7:
        if (x21 == 0) goto B23;
        Mysekai.EventDispatcher.Remove(/* … */);

    B28:
        if (x0 == 0) goto B23;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.CanvasGroup.set_ignoreParentGroups(/* … */);
        if (x0 == 0) goto B29;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B29:
        if (x0 == 0) goto B14;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        // cmp w8, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        // cmp x9, x8

    B19:
        // cmp w8, #0
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        // cmp x9, x8

    B22:
        // cmp w8, #0
        DG.Tweening.ShortcutExtensions46.DOAnchorPos(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B23:
        UnresolvedCall();
    }

    private void SetUIInScreenShotMode(bool shows, float delaySecond = 0)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<Mysekai.ScreenLayerMysekaiTalk.<>c__DisplayClass74_0>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B13:
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        // cmp w8, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B10:
        UnresolvedCall();
    }

    private void SetupOutGame(bool isOutGame)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.GameObject.SetActive);

    B7:
        UnresolvedCall();
    }

    private UniTask SetupOutGameCharacterList(Character2DModel[] character2DModelList)
    {
        // Async MoveNext: 1156 bytes, 73 blocks, 29 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiTalkOutGameCharacterList.SetAsFirstSibling x1
        // Async call: Sekai.Mysekai.MysekaiTalkOutGameCharacterList.SetAsync x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowMenuAndHideMenuButton(bool immediately = false)
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScenarioMenu.Open);

    B4:
        UnresolvedCall();
    }

    private void ShowMenuButton(bool immediately = false)
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B3:
        UnresolvedCall();
    }

    public void ShowTalkWindow()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.CanvasGroup.alpha;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.PL) goto B11;
        return;

    B11:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B6:
        UnresolvedCall();
    }

    public UniTask ShowTextAsync(string text, Action onEnd)
    {
        // Async MoveNext: 1476 bytes, 96 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: System.String.get_Chars x1
        // Async call: System.Text.StringBuilder..ctor x1
        // Async call: System.Text.StringBuilder.Append x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_gameObject x1
        // Generated implementations: 2, 1488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TakeScreenShotAsync()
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B8:
        if (w8 == 0) goto B21;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B15:
        if (x0 == 0) goto B23;
        ScreenShotUxGenerator.PlayUx(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<MysekaiScreenshotController>(/* … */);
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        if (x21 == 0) goto B23;
        MysekaiScreenshotController.TakeMysekaiScreenshotAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        UnresolvedCall();
    }

    public UniTask WaitClicked()
    {
        // Async MoveNext: 1008 bytes, 58 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1020 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Action get_ClickEvent()
    {
        return Result();
    }

    public bool get_IsAutoMode()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsPlayingTextAnimation()
    {
        return Result();
    }

    public Action get_SkipEvent()
    {
        return Result();
    }

    public void set_ClickEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_SkipEvent(Action value)
    {
        TailCall(Unresolved);
    }

}
