// Sekai.ScenarioAssetInfo
namespace Sekai;

class ScenarioAssetInfo
{
    public ScenarioAssetInfo()
    {
        TailCall(System.Object..ctor);
    }

    public void AddSePackData(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void AddUniqueScenarioSeData(string scenarioBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetEventStoryScenarioSeName(/* … */);
        TailCall(Sekai.ScenarioAssetInfo.AddSePackData);
    }

    public void AddVoicePackData(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);
        goto B22;

    B21:

    B22:
        if (x19 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B27;
        TailCall(System.Array.Clear);

    B26:

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private void CreateCharacterDownloadInfo(ScenarioSceneData scenarioData, ScreenLayerScenario.PlayScenarioType scenarioType)
    {
        // Generated implementations: 1, 40 bytes total.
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
        if (x21 == 0) goto B39;
        if (x26 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B40;

    B6:
        UnresolvedCall();

    B7:
        // cmp x28, x8
        if (ArmCondition.GE) goto B38;

    B40:
        UnresolvedCall();
        CallConstructor<ScenarioAssetInfo.<>c__DisplayClass28_0>(/* … */);
        if (x22 == 0) goto B39;
        // cmp w24, #1
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x26 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x24 == 0) goto B39;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 != 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x24 == 0) goto B39;
        MasterDataManager.GetMasterCostume2d(/* … */);
        if (x0 == 0) goto B39;

    B21:
        System.String.IsNullOrEmpty(/* … */);
        // cmp w0, #0

    B22:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        AssetBundleNames.GetLive2DModelName(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x0 == 0) goto B39;
        UnresolvedCall();

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B39;
        System.String.Format(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetLive2DMotionName(/* … */);
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 != 0) goto B6;
        goto B39;

    B36:
        if (w8 != 0) goto B24;
        goto B23;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private string[] CreateCharacterIconAssetBundleNames(ScenarioSnippetTalk[] scenarioSnippetTalks)
    {
        // Generated implementations: 6, 340 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x20 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x20 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        if (x20 != 0) goto B30;
        goto B27;

    B26:
        UnresolvedCall();
        if (x20 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x20 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x20 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x20 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public void CreateData(ScenarioSceneData scenarioData, ScreenLayerScenario.PlayScenarioType scenarioType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScenarioAssetInfo.EnqueueAssetBundles(/* … */);
        TailCall(Sekai.ScenarioAssetInfo.CreateCharacterDownloadInfo);
    }

    private void EnqueueAssetBundles(ScenarioSceneData scenario)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B118;
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        if (x21 == 0) goto B118;
        goto B8;

    B7:
        // cmp x23, x8
        if (ArmCondition.GE) goto B11;

    B8:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B11:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetScenarioBackgroundName(/* … */);
        if (x0 == 0) goto B118;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x0 == 0) goto B118;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        if (x21 == 0) goto B28;
        goto B23;

    B22:
        // cmp w22, w8
        if (ArmCondition.GE) goto B32;

    B23:
        if (x24 == 0) goto B118;
        // cmp w8, #7
        if (ArmCondition.NE) goto B22;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B22;

    B28:

    B29:
        if (x11 == 0) goto B118;
        // cmp w11, #7
        if (ArmCondition.EQ) goto B118;
        // cmp w9, w8
        if (ArmCondition.LT) goto B29;

    B32:
        if (x21 == 0) goto B118;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        goto B38;

    B36:
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B37:
        // cmp x23, x8
        if (ArmCondition.GE) goto B41;

    B38:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (x0 != 0) goto B36;
        goto B118;

    B41:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (x0 == 0) goto B118;
        System.String.ToLower(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        AssetBundleNames.GetScenarioBgmName(/* … */);
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        AssetBundleNames.GetScenarioSEName(/* … */);
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetScenarioSEName(/* … */);
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B68;
        goto B56;

    B54:
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B55:
        // cmp w23, w8
        if (ArmCondition.GE) goto B68;

    B56:
        if (x25 == 0) goto B118;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (x0 == 0) goto B118;
        System.String.ToLower(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        AssetBundleNames.GetScenarioBgmName(/* … */);
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B64:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x0 != 0) goto B54;
        goto B118;

    B68:
        if (x24 == 0) goto B118;
        // cmp w8, #1
        if (ArmCondition.LT) goto B98;
        goto B73;

    B71:
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B72:
        // cmp x20, x8
        if (ArmCondition.GE) goto B98;

    B73:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B118;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B72;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B118;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B89;
        // cmp w8, #1
        if (ArmCondition.NE) goto B72;
        System.String.Format(/* … */);
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        AssetBundleNames.GetScenarioPartVoiceBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B118;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B86;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B86;
        if (x0 == 0) goto B118;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B86:
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        AssetBundleNames.GetPartVoiceAssetName(/* … */);
        goto B93;

    B89:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B72;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        AssetBundleNames.GetSubCharacterPartVoiceAssetName(/* … */);

    B93:
        AssetBundleNames.GetScenarioStartAppPartVoiceBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B118;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B72;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;
        if (x0 != 0) goto B71;
        goto B118;

    B98:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B116;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B118;
        MasterDataManager.GetMasterEpisodeMusicVideoCostume(/* … */);
        if (x0 == 0) goto B116;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B118;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B118;
        UnresolvedCall();
        CallConstructor<MusicVideoLiveBootData>(/* … */);
        BootAssetUtility.GetPrePreDownloadAssetBundleNameList(/* … */);
        BootAssetUtility.GetEpisodeMusicVideoDownloadAssetBundleNameList(/* … */);
        if (x22 == 0) goto B118;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B105:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B114;
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B110;
        goto B111;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B111;

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B105;
        if (x0 == 0) goto B119;
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B105;

    B114:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B115:

    B116:
        ScenarioAssetInfo.CreateCharacterIconAssetBundleNames(/* … */);
        if (x0 == 0) goto B118;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B118:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B115;
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FinalizeData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnresolvedCall();
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        goto B15;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        goto B26;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B49;
        goto B49;
        goto B53;
        goto B53;
        goto B57;
        goto B57;
        goto B49;
        goto B53;
        goto B57;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B61;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        goto B59;

    B56:
        UnresolvedCall();
        goto B61;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    public ActionSetData get_ActionSetData()
    {
        return Result();
    }

    public ActionSetPlayer get_ActionSetPlayer()
    {
        return Result();
    }

    public List<string> get_DownloadFiles()
    {
        return Result();
    }

    public List<string> get_IncludeSoundDataBundles()
    {
        return Result();
    }

    public List<string> get_LoadedSoundBundles()
    {
        return Result();
    }

    public List<string> get_UseAssetBundles()
    {
        return Result();
    }

    public List<string> get_UseSoundBundles()
    {
        return Result();
    }

    public void set_ActionSetData(ActionSetData value)
    {
        TailCall(Unresolved);
    }

    public void set_ActionSetPlayer(ActionSetPlayer value)
    {
        TailCall(Unresolved);
    }

}
