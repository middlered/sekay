// Sekai.UIPartsLive2DCharacterViewer
namespace Sekai;

class UIPartsLive2DCharacterViewer
{
    public UIPartsLive2DCharacterViewer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void ChangeCharacter(int characterId, UnitType unitType, Func<string> getDefaultMotion, Action onShowed)
    {
        UnresolvedCall();
        // cmp w9, #2
        if (ArmCondition.LO) goto B3;
        // cmp w8, #2
        // ccmp w8, #4, #4, ne
        if (ArmCondition.NE) goto B4;
        UIPartsLive2DCharacterViewer.CreateBuildData(/* … */);
        TailCall(Unresolved);

    B3:
        UIPartsLive2DCharacterViewer.CreateBuildData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsLive2DCharacterViewer.StartDownload);

    B4:
        return;
    }

    public void ChangeFacial(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void ChangeMotion(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private UIPartsLive2DCharacterViewer.ModelBuildData CreateBuildData(int characterId, UnitType unitType, BondsUtility.SetupType setupType, bool isNextGrade = true, bool isFixedCostume = false)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Enum.ToString(/* … */);
        if (x25 == 0) goto B25;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        SpecialSeasonUtility.IsAprilFool(/* … */);
        if (w0 == 0) goto B16;
        if ((w21 & (1UL << 0)) != 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x21 == 0) goto B30;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 != 0) goto B20;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UIPartsLive2DCharacterViewer.GetCostume2d(/* … */);
        goto B19;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UIPartsLive2DCharacterViewer.GetCostume2d(/* … */);

    B19:
        if (x0 == 0) goto B29;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetLive2DModelName(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        AssetBundleNames.GetLive2DMotionName(/* … */);
        UnresolvedCall();

    B24:
        return Result();

    B25:
        UnresolvedCall();
        goto B64;

    B26:
        UnresolvedCall();
        goto B64;

    B27:
        UnresolvedCall();
        goto B64;

    B28:
        UnresolvedCall();
        goto B64;

    B29:
        UnresolvedCall();
        goto B64;

    B30:
        UnresolvedCall();
        goto B64;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        AssetBundleNames.GetLive2DModelName(/* … */);
        if (x19 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleNames.GetLive2DModelName(/* … */);
        UnresolvedCall();
        goto B24;

    B63:
        UnresolvedCall();
        UnresolvedCall();

    B64:

    B65:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Destroy()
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
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B30;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B9:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B4;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 == 0) goto B38;
        if (w8 != 0) goto B40;
        goto B39;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B50;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B20;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UIPartsLive2DCharacterViewer.DestroyModel(/* … */);
        return;

    B50:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool DestroyModel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B20;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B15:
        if (x8 == 0) goto B17;

    B16:
        Live2D.Live2DModelLoader.Destroy(/* … */);
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B19;
        Live2D.Live2DMotionLoader.Destroy(/* … */);
        UnresolvedCall();

    B19:
        return Result();

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B3:
        if (x0 == 0) goto B13;
        Live2D.UIModelView.DestroyModelOnly(/* … */);
        if (x8 != 0) goto B16;
        goto B17;

    B13:
        UnresolvedCall();
    }

    private MasterCostume2d GetCostume2d(int character2dId, long timestamp)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B12;

    B6:
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B8;
        return Result();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B12;
        TailCall(Sekai.MasterDataManager.GetMasterCostume2d);

    B12:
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Live2dViewerUtility.GenerateLive2DViewData(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B12;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;

    B12:
        goto B24;

    B13:
        if (w8 == 0) goto B16;
        if (x20 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        CP.MathUtility.GetRandomIndex(/* … */);
        if (x19 == 0) goto B25;
        // cmp w0, w8
        if (ArmCondition.HS) goto B26;
        if (x8 == 0) goto B25;

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public void HideCharacter()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if (x0 == 0) goto B2;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        TailCall(Sekai.UIPartsLive2DCharacterViewer.SetEnableTap);

    B2:
        UnresolvedCall();
    }

    public void InitializeCharacterHeightConstantsValue()
    {
        // Generated implementations: 2, 56 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterGameCharacterMap(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B34;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        goto B19;

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B33;

    B19:
        // cmp w8, #0
        if (ArmCondition.LE) goto B21;
        System.Linq.Enumerable.Max(/* … */);
        System.Linq.Enumerable.Min(/* … */);
        return;

    B21:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B23:
        if (w8 == 0) goto B31;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogError);

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B33:
        UnresolvedCall();
    }

    public void LipPlay(int lipLevelIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B10;
        // cmp w9, w19
        if (ArmCondition.LS) goto B11;
        TailCall(Sekai.Live2D.Live2DVoice.SetValue);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void LipStop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Live2D.Live2DVoice.SetValue);

    B6:
        UnresolvedCall();
    }

    private IEnumerator LoadModel(Action onFinished)
    {
        // Generated implementations: 6, 1844 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishDownload(AssetManager.BundleElement element)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        // cmp w8, #8
        if (ArmCondition.NE) goto B6;
        // cmp w8, #2
        if (ArmCondition.GE) goto B8;
        return;

    B6:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B8:
        if (x1 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsLive2DCharacterViewer.StartDownload);

    B21:
        if (w8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B23:
        if (w8 == 0) goto B27;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B17;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x20 == 0) goto B17;
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B27:
        UnresolvedCall();
        goto B24;

    B17:
        UnresolvedCall();
    }

    private void OnLoadModelFinished()
    {
        if (x1 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsLive2DCharacterViewer.StartDownload);

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        TailCall(Sekai.UIPartsLive2DCharacterViewer.ShowCharacter);
    }

    public void PlayVoice(string voiceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CriWare.CriAtomExPlayback.Stop(/* … */);

    B14:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Live2D.Live2DVoice.Play(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void ResetVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Live2D.Live2DVoice.Reset);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetAnimationNormalizeTime(int layerIndex, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Live2D.ScenarioModel.SetAnimationNormalizeTime);

    B5:
        UnresolvedCall();
    }

    public void SetEnableTap(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (x20 == 0) goto B9;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void SetupCharacter(BondsUtility.SetupType setupType, Func<string> getDefaultMotion, Action onShowed)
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
        UnresolvedCall();
        CallConstructor<DeckListView.DeckListData>(/* … */);
        if (x20 == 0) goto B25;
        if (x8 == 0) goto B26;
        // cmp w9, w10
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B30;
        if (x20 == 0) goto B31;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        if (x0 == 0) goto B32;
        _ = UserCharacterCostume3D.UnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B68;
        CardViewDataBase.GetUnitType(/* … */);
        UIPartsLive2DCharacterViewer.CreateBuildData(/* … */);
        UnresolvedCall();
        goto B24;

    B67:
        if (x0 == 0) goto B33;

    B68:
        _ = UserCharacterCostume3D.UnitType;
        UIPartsLive2DCharacterViewer.CreateBuildData(/* … */);
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UIPartsLive2DCharacterViewer.StartDownload(/* … */);
        return;

    B25:
        UnresolvedCall();
        goto B62;

    B26:
        UnresolvedCall();
        goto B62;

    B27:
        UnresolvedCall();
        goto B62;

    B28:
        UnresolvedCall();
        goto B62;

    B29:
        UnresolvedCall();
        goto B62;

    B30:
        UnresolvedCall();
        goto B62;

    B31:
        UnresolvedCall();
        goto B62;

    B32:
        UnresolvedCall();
        goto B62;

    B33:
        UnresolvedCall();
        goto B62;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        TailCall(CP.LogUtility.LogException);

    B61:
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupCharacter(int characterId, UnitType unitType, BondsUtility.SetupType setupType, Action onShowed, bool isNextGrade = true, bool isFixedCostume = false)
    {
        UnresolvedCall();
        UIPartsLive2DCharacterViewer.CreateBuildData(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.UIPartsLive2DCharacterViewer.StartDownload);
    }

    public void SetupCharacterPosition(float shortestPositionY, float tallestPositionY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        // cmp w9, w10
        // cmp w8, w9
        // fcmp s1, s3
        // fcmp s1, #0.0
        _ = UnityEngine.RectTransform.anchoredPosition;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    public void ShowCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B5;
        Live2D.Live2DModelView<object>.FadeOpacity(/* … */);
        TailCall(CP.SystemUtility.SafeCallback);

    B5:
        UnresolvedCall();
    }

    private void StartDownload()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B3:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B15;

    B9:
        UnresolvedCall();
    }

    public void StopVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B11;
        TailCall(Sekai.Live2D.Live2DVoice.StopVoice);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public int get_Character2dId()
    {
        return Result();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public string get_CurrentMotionName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Live2D.Live2DModel.get_CurrentMotionName);

    B5:
        UnresolvedCall();
    }

    public bool get_IsShowWait()
    {
        return Result();
    }

    public string get_NextMotion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B6;
        _ = Live2D.ScenarioModel.NextMotion;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public UIPartsLive2DCharacterViewer.Status get_SetupStatus()
    {
        return Result();
    }

    public BondsUtility.SetupType get_SetupType()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    private void set_Character2dId(int value)
    {
        return;
    }

    private void set_CharacterId(int value)
    {
        return;
    }

    public void set_IsShowWait(bool value)
    {
        return;
    }

    private void set_SetupType(BondsUtility.SetupType value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 1.
}
