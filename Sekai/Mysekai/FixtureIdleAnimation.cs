// Sekai.Mysekai.FixtureIdleAnimation
namespace Sekai.Mysekai;

class FixtureIdleAnimation
{
    static FixtureIdleAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        return Result();
    }

    public FixtureIdleAnimation()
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

    public void ChangeEyeBlinkPattern(string patternName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.FixtureIdleAnimation.ChangeEyeOffset(/* … */);
        return;
    }

    public void ChangeEyeOffset(int index)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w20, #0
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B11;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Material.SetFloat);

    B11:
        UnresolvedCall();
    }

    private void ChangeFixtureCharacterAction(FixtureIdleAnimationController action, FixtureIdleAnimationState next)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B23;
        Mysekai.FixtureIdleAnimationItem.InitializeItemRoot(/* … */);

    B8:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        Scripts.FixtureIdleAnimationController.Setup(/* … */);
        if (x0 == 0) goto B23;
        Scripts.FixtureIdleAnimationController.BindAnimator(/* … */);
        if (x0 == 0) goto B23;
        Scripts.FixtureIdleAnimationController.BindFixtureCharacter(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.Scripts.FixtureIdleAnimationController.Play);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B17:
        if (x0 == 0) goto B23;
        Scripts.FixtureIdleAnimationController.Stop(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.Destroy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B23:
        UnresolvedCall();
    }

    public void ChangeIdleIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B11;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeFixtureCharacterAction(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void ChangeInitializeAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x20 == 0) goto B10;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x20 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeFixtureCharacterAction(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeEyeOffset(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeMouthOffset(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void ChangeMouthOffset(int index)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w20, #0
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B11;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Material.SetFloat);

    B11:
        UnresolvedCall();
    }

    public void ChangeMouthPattern(string patternName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCAvatarLipSyncDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.FixtureIdleAnimation.ChangeMouthOffset(/* … */);
        return;
    }

    private UniTask ChangeMouthTextureRandomTime(int index, int rangeS, int rangeE)
    {
        // Async MoveNext: 1024 bytes, 65 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ChangeMouthOffset x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 2, 1036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ChangeNotTalkAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.FixtureIdleAnimation.LotteryRandomAction(/* … */);
        if (x0 == 0) goto B11;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeFixtureCharacterAction(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void ChangeTalkTimeline(string actionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        System.String.Concat(/* … */);
        if (x21 == 0) goto B10;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x20 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeFixtureCharacterAction(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void ChangeTalkWaitAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B11;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.FixtureIdleAnimation.ChangeFixtureCharacterAction(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void DeleteEmoticon()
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B5;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;
        goto B5;

    B19:
        goto B6;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (x19 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);

    B25:
        return;

    B26:
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (x8 == 0) goto B13;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B16;
        Scripts.FixtureIdleAnimationController.Stop(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B20;
        UnityEngine.Object.Destroy(/* … */);
        if (x8 != 0) goto B17;

    B13:
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if (x8 != 0) goto B17;
        goto B13;

    B16:
        UnresolvedCall();
    }

    public UniTask Initialize(int fixtureId)
    {
        // Async MoveNext: 1052 bytes, 63 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ChangeInitializeAnimation x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.LoadAssetBundle x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.LoadMasterData x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.SetupMaterial x1
        // Async call: UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void InitializeItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimationItem.InitializeItemRoot);

    B6:
        UnresolvedCall();
    }

    private UniTask LipSync()
    {
        // Async MoveNext: 2576 bytes, 179 blocks, 75 conditional branches.
        // Async call: CriWare.CriAtomExOutputAnalyzer.GetRms x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ChangeMouthOffset x3
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ChangeMouthTextureRandomTime x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 2, 2588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask LoadAssetBundle()
    {
        // Async MoveNext: 1256 bytes, 65 blocks, 21 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.AssetBundleNames.GetFixtureTimelineAssetBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1268 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LoadMasterData()
    {
        // Generated implementations: 3, 116 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterFixture(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMysekaiFixtureIdleTimelines(/* … */);
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B21;
        goto B18;

    B9:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B11:
        if (w8 == 0) goto B39;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if (x21 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B31;
        if (x21 != 0) goto B35;
        goto B32;

    B31:
        UnresolvedCall();
        if (x21 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B36:
        return;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B41:
        UnresolvedCall();
    }

    private MasterMysekaiFixtureIdleTimeline LotteryRandomAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B32;
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        goto B8;

    B6:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B16;

    B8:
        // cmp x1, x9
        if (ArmCondition.EQ) goto B43;
        if (x1 != 0) goto B6;
        goto B32;

    B11:
        // cmp w8, #0
        if (ArmCondition.LE) goto B34;

    B13:
        // cmp x1, x9
        if (ArmCondition.NE) goto B31;
        if (ArmCondition.NE) goto B13;

    B16:
        UnityEngine.Random.Range(/* … */);
        if (x20 != 0) goto B19;
        goto B32;

    B18:
        UnityEngine.Random.Range(/* … */);

    B19:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.GT) goto B20;
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return Result();

    B31:
        if (x1 != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B39;
        goto B30;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnReceiveChangeEyeEvent(int index)
    {
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeEyeOffset);
    }

    public void OnReceiveChangeMouthEvent(int index)
    {
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeMouthOffset);
    }

    private void SetParentEmoticon(AvatarEmoticonParticleView emoticonParticle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B15;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B18;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B12;

    B18:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        goto B12;

    B19:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B12:
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x20 == 0) goto B15;
        TailCall(UnityEngine.Transform.SetParent);

    B15:
        UnresolvedCall();
    }

    public void SetupMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B6;

    B5:
        // cmp w27, w8
        if (ArmCondition.GE) goto B38;

    B6:
        if (x0 == 0) goto B39;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B12;

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B11:
        // cmp x23, x8
        if (ArmCondition.GE) goto B5;

    B12:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        goto B22;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x25 == 0) goto B39;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B39;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B22;
        UnresolvedCall();
        goto B11;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        goto B42;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x25 == 0) goto B39;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B39;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B42;
        UnresolvedCall();

    B42:
        if (w9 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B45;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B45:
        if (w9 != 0) goto B41;
        UnresolvedCall();
        goto B41;

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    public UniTask ShowEmoticonAsync(string emoticonName, bool isPlaySe, Camera camera)
    {
        // Async MoveNext: 1220 bytes, 64 blocks, 26 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.EmoticonFactory.CreateEmoticonAsync x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ShowEmoticonParticle x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ShowEmoticonSprite x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1232 bytes total.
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

    public void ShowEmoticonParticle(IAvatarEmoticonView emoticonView, Camera targetCamera, bool isPlaySe)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x0 == 0) goto B17;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B17;
        Mysekai.AvatarEmoticonParticleView.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B17;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.SetParentEmoticon);

    B17:
        UnresolvedCall();
    }

    public void ShowEmoticonSprite(IAvatarEmoticonView emoticonView, Camera targetCamera, bool isPlaySe)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        goto B15;

    B13:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.gameObject;

    B15:
        if (x22 == 0) goto B17;
        TailCall(Sekai.Mysekai.AvatarEmoticonSpriteView.Setup);

    B17:
        UnresolvedCall();
    }

    public void StartLipSync(CriAtomExOutputAnalyzer analyzer)
    {
        UnresolvedCall();
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate);
    }

    public void StopLipSync()
    {
        UnresolvedCall();
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private bool TrySetEyeMaterial(Material mat)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B7;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool TrySetMouthMaterial(Material mat)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B7;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B7:
        UnresolvedCall();
    }

    public void UpdateMouth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public FixtureIdleAnimationController get_CurrentAction()
    {
        return Result();
    }

    public FixtureIdleAnimationState get_CurrentState()
    {
        return Result();
    }

}
