// Sekai.UIPartsLive2DAndTalkWindowViewer
namespace Sekai;

class UIPartsLive2DAndTalkWindowViewer
{
    public UIPartsLive2DAndTalkWindowViewer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeCharacter(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Live2dViewerUtility.GenerateLive2DViewData(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B12;
        UIPartsLive2DCharacterViewer.ChangeCharacter(/* … */);
        UIPartsLive2DAndTalkWindowViewer.SetupSerif(/* … */);
        return;

    B9:
        UnresolvedCall();
        goto B27;

    B10:
        UnresolvedCall();
        goto B27;

    B11:
        UnresolvedCall();
        goto B27;

    B12:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TailCall(CP.LogUtility.LogException);

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeCharacter(int characterId, UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Live2dViewerUtility.GenerateLive2DViewData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B7;
        UIPartsLive2DCharacterViewer.ChangeCharacter(/* … */);
        TailCall(Sekai.UIPartsLive2DAndTalkWindowViewer.SetupSerif);

    B7:
        UnresolvedCall();
    }

    private IEnumerator ClickLive2DAsync(Func<List<string>> ignoreMotionFunc)
    {
        // Generated implementations: 6, 376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DestroyCharacter()
    {
        if (x8 == 0) goto B5;
        UIPartsLive2DAndTalkWindowViewer.UnloadSerifAssetBundle(/* … */);
        if (x0 == 0) goto B5;
        UIPartsLive2DCharacterViewer.Destroy(/* … */);
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private bool EnablePlaySerif()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B3;
        return Result();

    B3:
        return Result();
    }

    public int GetCharacterId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private string GetDefaultMotion()
    {
        // Generated implementations: 2, 48 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B30;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Live2dViewerUtility.GenerateLive2DViewData(/* … */);
        UnresolvedCall();

    B7:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B16;
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B17;

    B16:
        return Result();

    B17:
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B31;

    B25:
        CP.MathUtility.GetRandomIndex(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B29;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B25;
        if (x8 == 0) goto B30;
        return Result();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        CP.MathUtility.GetRandomIndex(/* … */);
        UnresolvedCall();
    }

    public UnitType GetUnitType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void InitTalkWindowScale()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public void OnBoot()
    {
        return;
    }

    public void OnChangeUILayer(MenuScreenType screenType, float posX)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        // cmp w21, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B24;
        // cmp x9, x8

    B24:
        DG.Tweening.ShortcutExtensions46.DOAnchorPosX(/* … */);
        goto B13;

    B25:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x21 == 0) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        UIPartsLive2DAndTalkWindowViewer.set_VisibleTalkWindow(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B28;

    B16:
        return;

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if ((w23 & (1UL << 0)) != 0) goto B16;
        TailCall(Sekai.UIPartsLive2DAndTalkWindowViewer.PlaySerif);

    B20:
        UnresolvedCall();
    }

    public void OnClickLive2D(Func<List<string>> ignoreMotionFunc)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void OnExitStart()
    {
        if (w8 == 0) goto B5;
        if (x0 == 0) goto B6;
        TalkWindow.SetVisible(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnFinishedLoadVoice(bool success)
    {
        if (w1 == 0) goto B5;
        // cmp w8, #0
        if (ArmCondition.GT) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.UIPartsLive2DAndTalkWindowViewer.PlaySerif);

    B5:
        return;
    }

    public void OnInitComponent(bool IsManualSetup)
    {
        if ((w1 & (1UL << 0)) != 0) goto B2;
        UIPartsLive2DAndTalkWindowViewer.SetupCharacter(/* … */);

    B2:
        return;
    }

    private void OnShowedCharacter(Func<List<string>> ignoreMotionFunc)
    {
        UIPartsLive2DAndTalkWindowViewer.SetupChracterPosition(/* … */);
        // cmp w8, #0
        if (ArmCondition.GT) goto B1;
        // cmp w8, #1
        if (ArmCondition.NE) goto B1;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B1;
        UIPartsLive2DAndTalkWindowViewer.PlaySerif(/* … */);

    B1:
        if (x8 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;
    }

    private void OnTalkWindowOnHalfLetter(int characterId, bool isLastLetter)
    {
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B23:
        if (x8 != 0) goto B6;
        goto B21;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B25:
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B6:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UIPartsLive2DCharacterViewer.LipPlay(/* … */);
        if (w20 == 0) goto B20;
        if (x19 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.Live2D.Live2DVoice.SetValue);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void PlaySerif(Func<List<string>> ignoreMotionFunc)
    {
        // Generated implementations: 3, 168 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B80;
        if (w8 == 0) goto B80;
        if (x21 == 0) goto B9;
        CallIndirect(x8);
        if (x20 == 0) goto B10;

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B11;
        if (x23 != 0) goto B15;
        goto B12;

    B9:
        if (x20 != 0) goto B6;

    B10:
        UnresolvedCall();
        goto B145;

    B11:
        UnresolvedCall();
        if (x23 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B19:
        goto B32;

    B20:
        if (x22 == 0) goto B90;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;

    B22:
        if (w8 == 0) goto B25;
        if (x21 != 0) goto B147;
        goto B26;

    B25:
        UnresolvedCall();
        if (x21 != 0) goto B147;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B147:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B30:
        CP.MathUtility.GetRandomIndex(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B82;
        // cmp x1, x8
        if (ArmCondition.EQ) goto B30;

    B32:
        UnresolvedCall();
        if (x8 == 0) goto B86;
        if (x22 == 0) goto B83;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        CallIndirect(x9);
        if (x8 == 0) goto B87;
        if (x22 == 0) goto B84;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x8 == 0) goto B88;
        if (x8 == 0) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B151;
        if (x8 == 0) goto B92;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B154;

    B151:
        // cmp w1, #1
        if (ArmCondition.LT) goto B66;
        if (x21 == 0) goto B98;
        UIPartsLive2DCharacterViewer.LipPlay(/* … */);
        goto B157;

    B66:
        if (x21 == 0) goto B85;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (x8 == 0) goto B85;
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B85;
        Live2D.Live2DVoice.SetValue(/* … */);
        goto B157;

    B154:
        if (x8 == 0) goto B99;
        if (x0 == 0) goto B100;
        UIPartsLive2DCharacterViewer.PlayVoice(/* … */);

    B157:
        if ((w8 & (1UL << 0)) == 0) goto B80;
        if (x9 == 0) goto B93;
        if (x8 == 0) goto B94;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B95;
        TalkWindow.SetWordsInfo(/* … */);
        if (x0 == 0) goto B96;
        TalkWindow.Play(/* … */);
        if (x0 == 0) goto B97;
        CallIndirect(x9);

    B80:
        return;

    B82:
        UnresolvedCall();
        goto B145;

    B83:
        UnresolvedCall();
        goto B145;

    B84:
        UnresolvedCall();
        goto B145;

    B85:
        UnresolvedCall();
        goto B145;

    B86:
        UnresolvedCall();
        goto B145;

    B87:
        UnresolvedCall();
        goto B145;

    B88:
        UnresolvedCall();
        goto B145;

    B89:
        UnresolvedCall();
        goto B145;

    B90:
        UnresolvedCall();
        goto B145;

    B91:
        UnresolvedCall();
        goto B145;

    B92:
        UnresolvedCall();
        goto B145;

    B93:
        UnresolvedCall();
        goto B145;

    B94:
        UnresolvedCall();
        goto B145;

    B95:
        UnresolvedCall();
        goto B145;

    B96:
        UnresolvedCall();
        goto B145;

    B97:
        UnresolvedCall();
        goto B145;

    B98:
        UnresolvedCall();
        goto B145;

    B99:
        UnresolvedCall();
        goto B145;

    B100:
        UnresolvedCall();
        goto B145;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B146;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B144;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B143;
        UnresolvedCall();

    B143:
        CP.LogUtility.LogException(/* … */);
        goto B80;

    B144:
        UnresolvedCall();
        UnresolvedCall();

    B145:
        UnresolvedCall();

    B146:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAnimationNormalizeTime(int layerIndex, float time)
    {
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Live2D.ScenarioModel.SetAnimationNormalizeTime);

    B6:
        UnresolvedCall();
    }

    public void SetEnableTap(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsLive2DCharacterViewer.SetEnableTap);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetupCharacter(Action onShowCharacter, BondsUtility.SetupType type = (BondsUtility.SetupType)0, Func<List<string>> ignoreMotionFunc)
    {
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x23 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x23 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UIPartsLive2DCharacterViewer.SetEnableTap(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B11;
        UIPartsLive2DCharacterViewer.SetupCharacter(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UIPartsLive2DAndTalkWindowViewer.SetupSerif);

    B11:
        UnresolvedCall();
    }

    public void SetupCharacter(int characterId, BondsUtility.SetupType setupType = (BondsUtility.SetupType)0, Action onShowCharacter, Func<List<string>> ignoreMotionFunc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsLive2DAndTalkWindowViewer.SetupCharacter);

    B5:
        UnresolvedCall();
    }

    public void SetupCharacter(int characterId, UnitType unitType, BondsUtility.SetupType setupType = (BondsUtility.SetupType)0, Action onShowCharacter, Func<List<string>> ignoreMotionFunc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x24 == 0) goto B23;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x24 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UIPartsLive2DCharacterViewer.SetEnableTap(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Live2dViewerUtility.GenerateLive2DViewData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B24;
        UnresolvedCall();
        UIPartsLive2DCharacterViewer.CreateBuildData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UIPartsLive2DCharacterViewer.StartDownload(/* … */);
        UIPartsLive2DAndTalkWindowViewer.SetupSerif(/* … */);
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        goto B33;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(CP.LogUtility.LogException);

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupChracterPosition()
    {
        // Generated implementations: 3, 256 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        MasterDataManager.GetMasterGameCharacterMap(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        ImprovedLinq.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B42;
        // cmp w9, w10
        // cmp w8, w9
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B45;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s10, s0
        // fcmp s10, #0.0
        if (x20 == 0) goto B36;
        // cmp x9, x8
        if (ArmCondition.NE) goto B36;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        goto B79;

    B37:
        UnresolvedCall();
        goto B79;

    B38:
        UnresolvedCall();
        goto B79;

    B39:
        UnresolvedCall();
        goto B79;

    B40:
        UnresolvedCall();
        goto B79;

    B41:
        UnresolvedCall();
        goto B79;

    B42:
        UnresolvedCall();
        goto B79;

    B43:
        UnresolvedCall();
        goto B79;

    B44:
        UnresolvedCall();
        goto B79;

    B45:
        UnresolvedCall();
        goto B79;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        CP.LogUtility.LogException(/* … */);
        goto B35;

    B78:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSerif()
    {
        // Generated implementations: 2, 160 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UIPartsLive2DAndTalkWindowViewer.UnloadSerifAssetBundle(/* … */);
        if (x8 != 0) goto B7;
        if (x8 == 0) goto B70;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        Live2dViewerUtility.GenerateLive2DViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B7:
        if (w8 == 0) goto B17;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x22 == 0) goto B70;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (w8 == 0) goto B20;

    B14:
        if (w8 == 0) goto B102;
        if (x1 != 0) goto B104;
        goto B24;

    B17:
        UIPartsLive2DAndTalkWindowViewer.SetupTypeToMasterName(/* … */);
        if (x8 == 0) goto B70;
        UnresolvedCall();
        if (x8 == 0) goto B70;
        UnresolvedCall();
        goto B36;

    B20:
        UIPartsLive2DAndTalkWindowViewer.SetupTypeToMasterName(/* … */);
        if (x8 == 0) goto B70;
        UnresolvedCall();
        if (x8 == 0) goto B70;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B109;
        if ((w8 & (1UL << 0)) == 0) goto B110;

    B96:
        if (w8 == 0) goto B111;

    B97:
        if ((w8 & (1UL << 0)) != 0) goto B99;

    B98:
        UnresolvedCall();

    B99:
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        goto B108;

    B102:
        UnresolvedCall();
        if (x1 != 0) goto B104;

    B24:
        if (w9 != 0) goto B103;
        UnresolvedCall();

    B103:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B104:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B33;
        if (x8 == 0) goto B113;
        if ((w8 & (1UL << 0)) == 0) goto B114;

    B106:
        if (x8 != 0) goto B51;
        goto B70;

    B33:
        UIPartsLive2DAndTalkWindowViewer.SetupTypeToMasterName(/* … */);
        if (x8 == 0) goto B70;
        UnresolvedCall();
        if (x8 == 0) goto B70;
        UnresolvedCall();

    B36:
        System.String.Format(/* … */);
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B38:
        if (w8 == 0) goto B47;

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:

    B108:
        CP.LogUtility.LogError(/* … */);
        UIPartsLive2DAndTalkWindowViewer.InitTalkWindowScale(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B109:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B96;

    B110:
        UnresolvedCall();
        if (w8 != 0) goto B97;

    B111:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B98;
        goto B99;

    B113:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B106;

    B114:
        UnresolvedCall();
        if (x8 == 0) goto B70;

    B51:
        if (x8 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B116:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        AssetBundleNames.GetSystemLive2DVoiceBundleName(/* … */);
        if (x0 == 0) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x0 == 0) goto B73;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B74;
        SoundManager.LoadSoundBundleAsync(/* … */);
        goto B55;

    B69:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B44;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B89;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B44;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string SetupTypeToMasterName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.GT) goto B24;
        if (w8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B24:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        if (w8 == 0) goto B18;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public void ShowCharacter()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsLive2DCharacterViewer.ShowCharacter);

    B5:
        UnresolvedCall();
    }

    private void UnloadSerifAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.UnloadSoundBundle(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsShowWait()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_NextMotion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public Action get_OnFinishSerif()
    {
        return Result();
    }

    public UIPartsLive2DCharacterViewer.Status get_States()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_VisibleTalkWindow()
    {
        return Result();
    }

    public void set_IsShowWait(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_OnFinishSerif(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_VisibleTalkWindow(bool value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B7;
        TalkWindow.SetVisible(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w19 == 0) goto B6;
        UIPartsLive2DAndTalkWindowViewer.InitTalkWindowScale(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
