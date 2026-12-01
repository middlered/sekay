// Sekai.Mysekai.Talk.MySekaiTalkEngine
namespace Sekai.Mysekai.Talk;

class MySekaiTalkEngine
{
    static MySekaiTalkEngine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MySekaiTalkEngine()
    {
        TailCall(System.Object..ctor);
    }

    private byte[] AssetBundleLoader(ref string filePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.TextAsset.get_bytes);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static void ChangeAnimation(long characterUnitId, string animName, float delay, float animationSpeed, bool playEndMotion, float animationBlendTime)
    {
        // Generated implementations: 1, 176 bytes total.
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
        if (x22 == 0) goto B7;
        UnresolvedCall();
        // fcmp s9, #0.0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeAnimationWithSuffixAsync(long characterUnitId, string animName, float delay, float animationSpeed, bool playEndMotion, float animationBlendTime, int motionSuffixType)
    {
        // Generated implementations: 1, 176 bytes total.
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
        if (x23 == 0) goto B7;
        UnresolvedCall();
        // fcmp s9, #0.0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeFixtureCharacterEye(int fixtureId, string name, float time)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass85_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeFixtureCharacterMouth(int fixtureId, string name, float time)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass86_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeFixtureTimeline(int fixtureId, string name, float time)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass84_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeNPCEye(long characterUnitId, string name, float time)
    {
        // Generated implementations: 1, 176 bytes total.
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
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ChangeNPCMouth(long characterUnitId, string name, float time)
    {
        // Generated implementations: 1, 160 bytes total.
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
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    private LuaEnv CreateAndSetupLuaEnv(string scenario)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B13;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B6:
        XLua.LuaEnv.ResetLoader(/* … */);
        UnresolvedCall();
        CallConstructor<XLua.LuaEnv.CustomLoader>(/* … */);
        if (x21 == 0) goto B13;
        XLua.LuaEnv.AddLoader(/* … */);
        if (x0 == 0) goto B13;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B13;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B13;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B13;
        XLua.LuaEnv.DoString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B13;
        XLua.LuaEnv.DoString(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private string DebugGetScenarioContent(string groupId, string luaName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B10;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B10;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B10;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.TextAsset.get_text);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public UniTask DebugInitializeAsync(IMySekaiTalkUIView view, IList<NPCAvatarPresenter> characters, string groupId, string luaName, FixtureController targetFixture)
    {
        // Async MoveNext: 1880 bytes, 102 blocks, 36 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.CreateAndSetupLuaEnv x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.DebugGetScenarioContent x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadSubCharacterVoiceIfYetNotLoaded x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadVoiceIfYetNotLoaded x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoopUpdate x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.OnComplete x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayTalk x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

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
        return Result();
    }

    public void Dispose()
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
        if (x0 == 0) goto B16;
        SoundManager.StopVoiceAll(/* … */);
        if (w8 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B18;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B9:
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B16;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B15;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        Mysekai.EventDispatcher.Remove(/* … */);

    B15:
        Mysekai.Talk.MySekaiTalkEngine.DisposeScenarioAssetBundle(/* … */);
        TailCall(Unresolved);

    B16:
        UnresolvedCall();
    }

    public static void DisposeEnv()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B4;

    B3:
        XLua.LuaEnv.Dispose(/* … */);

    B4:
        if (w8 == 0) goto B9;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;
        goto B4;

    B9:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static void DisposeFixture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void DisposeScenarioAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.AssetManager.Dispose);

    B5:
        UnresolvedCall();
    }

    public static IEnumerator Effect(long characterUnitId, string effectLabel)
    {
        // Generated implementations: 6, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<Effect>d__60>(/* … */);
        if (x20 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private static void ExecuteAllDelayCommands()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (x20 == 0) goto B9;

    B4:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B70;
        goto B59;

    B6:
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

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;

    B70:
        if (x9 == 0) goto B71;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B71:
        UnresolvedCall();
        goto B72;

    B17:

    B72:
        CallIndirect(x9);

    B19:
        if (x19 == 0) goto B55;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x19 == 0) goto B56;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x1 == 0) goto B57;
        CallIndirect(x8);
        goto B19;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B60;
        // cmp w24, #5
        if (ArmCondition.EQ) goto B47;
        if (w24 != 0) goto B53;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x19 == 0) goto B59;
        UnresolvedCall();
        if (w0 == 0) goto B54;
        // cmp w2, #1
        if (ArmCondition.LT) goto B53;
        System.Array.Clear(/* … */);

    B53:
        return;

    B54:
        return;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ExecuteElapsedCommands()
    {
        // Generated implementations: 2, 124 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B2:
        if (w8 == 0) goto B19;

    B3:
        if (x20 != 0) goto B7;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B7:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B57;
        if (w9 == 0) goto B81;
        if (x1 == 0) goto B82;

    B77:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;

    B78:
        if (x9 == 0) goto B79;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B14;

    B79:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B27;
        goto B47;

    B17:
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

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B19:
        UnresolvedCall();
        goto B3;

    B81:
        UnresolvedCall();
        if (x1 != 0) goto B77;

    B82:
        if (w10 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B78;

    B24:
        UnresolvedCall();

    B84:
        CallIndirect(x9);
        if (x0 == 0) goto B47;

    B27:

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x19 == 0) goto B60;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        if (x1 == 0) goto B58;
        CallIndirect(x8);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x19 != 0) goto B28;

    B47:
        UnresolvedCall();
        goto B61;

    B48:
        if (x20 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x19 != 0) goto B62;

    B57:
        return;

    B58:
        UnresolvedCall();
        goto B61;

    B59:
        UnresolvedCall();
        goto B61;

    B60:
        UnresolvedCall();

    B61:

    B62:
        UnresolvedCall();
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B49;
        goto B56;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static string ExtractOutGameAssetInfo(string input)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        if (x20 == 0) goto B11;
        System.Text.RegularExpressions.Regex.Matches(/* … */);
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
        TailCall(System.String.Join);

    B11:
        UnresolvedCall();
    }

    private static NPCAvatarPresenter FindNPCCharacter(long characterUnitId)
    {
        // Generated implementations: 1, 36 bytes total.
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
        if (x20 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Debug.LogError(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private static Vector3 GetCenterPosition()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B2:
        if (w8 == 0) goto B15;

    B23:
        if (x1 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        // cmp x9, #2
        if (ArmCondition.HS) goto B16;
        goto B19;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B15:
        UnresolvedCall();
        goto B23;

    B16:

    B17:
        if (ArmCondition.NE) goto B17;
        if (x11 == 0) goto B21;

    B19:

    B20:
        if (ArmCondition.NE) goto B20;

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    private static PlayerAvatarPresenter GetPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private string GetScenarioContent(MasterMysekaiCharacterTalk masterMysekaiCharacterTalk, bool isOutGame)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        UnresolvedCall();
        if (w19 == 0) goto B14;
        if (x22 == 0) goto B16;
        _ = UnityEngine.TextAsset.text;
        if (w9 == 0) goto B19;
        TailCall(Sekai.Mysekai.Talk.MySekaiTalkEngine.ExtractOutGameAssetInfo);

    B14:
        if (x22 == 0) goto B16;
        TailCall(UnityEngine.TextAsset.get_text);

    B19:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Talk.MySekaiTalkEngine.ExtractOutGameAssetInfo);

    B16:
        UnresolvedCall();
    }

    private string GetScenarioContent(string assetBundleName, string lua)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        UnresolvedCall();
        if (x21 == 0) goto B10;
        TailCall(UnityEngine.TextAsset.get_text);

    B10:
        UnresolvedCall();
    }

    private static ValueTuple<bool, Vector3> GetTargetPosition(long targetCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B24;
        Mysekai.Talk.MySekaiTalkEngine.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B25;

    B22:
        _ = Mysekai.NPCAvatarPresenter.Position;
        goto B13;

    B6:
        if (w8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;

    B9:
        if (x0 == 0) goto B27;
        _ = Mysekai.PlayerAvatarPresenter.Position;

    B13:
        goto B17;

    B24:
        UnresolvedCall();
        Mysekai.Talk.MySekaiTalkEngine.FindNPCCharacter(/* … */);
        if (x0 != 0) goto B22;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B30;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B19:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B9;

    B20:
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:

    B30:

    B17:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public static void HideEmoticon(long characterUnitId, float time)
    {
        // Generated implementations: 1, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass76_0>(/* … */);
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void HideFixtureEffect(string effectName, float delay)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass81_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void HideFixtureEmoticon(int fixtureId, float time)
    {
        // Generated implementations: 1, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass88_0>(/* … */);
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void HideTalkWindow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x19 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:
        TailJumpIndirect(x2);
    }

    private UniTask InitializeAsync(IMySekaiTalkUIView view, MasterMysekaiCharacterTalk masterMysekaiTalk, bool isOutGame)
    {
        // Async MoveNext: 2240 bytes, 129 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.MysekaiUtility.IsPlayVoice x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.CreateAndSetupLuaEnv x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.GetScenarioContent x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadSubCharacterVoiceIfYetNotLoaded x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadVoiceIfYetNotLoaded x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoopUpdate x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.OnComplete x2
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayTalk x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Debug.LogError x1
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

    public UniTask InitializeAsync(IMySekaiTalkUIView view, IList<NPCAvatarPresenter> characters, string assetBundleName, string lua, FixtureController fixtureController)
    {
        // Async MoveNext: 2620 bytes, 145 blocks, 53 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.MysekaiUtility.IsPlayVoice x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.CreateAndSetupLuaEnv x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.GetScenarioContent x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadVoiceIfYetNotLoaded x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.LoopUpdate x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.OnComplete x2
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayTalk x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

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
        return Result();
    }

    public static void InitializeEnv()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<XLua.LuaEnv>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Unresolved);
    }

    public UniTask InitializeInMysekaiAsync(IMySekaiTalkUIView view, IList<NPCAvatarPresenter> characters, MasterMysekaiCharacterTalk masterMysekaiTalk, FixtureController targetFixture)
    {
        // Async MoveNext: 1332 bytes, 75 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask InitializeInOutGameAsync(IMySekaiTalkUIView view, MasterMysekaiCharacterTalk masterMysekaiTalk, IEnumerable<int> characterUnitIds)
    {
        // Async MoveNext: 1068 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeAsync x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.InitializeEnv x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1080 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void Label(string label)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x20 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B12;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:

    B12:
        TailJumpIndirect(x3);
    }

    private static void LoadFixtureTalkVoiceAssetBundle(MasterCharacter2D mc2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMysekaiSubCharacterPartVoiceAssetName(/* … */);
        AssetBundleNames.GetMysekaiPartVoiceBundleName(/* … */);
        if (w9 == 0) goto B11;
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle);

    B7:
        return;

    B11:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle);
    }

    private static void LoadSubCharacterVoiceIfYetNotLoaded(MasterMysekaiCharacterTalk masterMysekaiTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetFixtureIdByMasterMysekaiCharacterTalk(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;
        if (w9 == 0) goto B11;
        TailCall(Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadSubCharacterVoiceIfYetNotLoaded);

    B6:
        return;

    B11:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.Talk.MySekaiTalkEngine.LoadSubCharacterVoiceIfYetNotLoaded);

    B8:
        UnresolvedCall();
    }

    private static void LoadSubCharacterVoiceIfYetNotLoaded(int fixtureId)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterMysekaiFixtureCharacter2ds(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x19 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        Mysekai.Talk.MySekaiTalkEngine.LoadFixtureTalkVoiceAssetBundle(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B20;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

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
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void LoadTalkVoiceAssetBundle(MasterCharacter2D mc2)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetPartVoiceAssetName(/* … */);
        AssetBundleNames.GetScenarioStartAppPartVoiceBundleName(/* … */);
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(/* … */);
        AssetBundleNames.GetMysekaiPartVoiceAssetName(/* … */);
        AssetBundleNames.GetMysekaiPartVoiceBundleName(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void LoadVoiceIfYetNotLoaded(string lua)
    {
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B34:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiTutorialVoiceBundleName(/* … */);
        goto B38;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B34;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.GameStateManager.HasContext(/* … */);
        if (w8 == 0) goto B13;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetMysekaiBirthdayTalkVoiceBundleName(/* … */);
        goto B38;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetMysekaiTalkVoiceAssetBundleName(/* … */);

    B38:
        if (w9 == 0) goto B41;
        Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(/* … */);
        if (w8 == 0) goto B42;

    B40:
        if (x20 != 0) goto B22;
        goto B29;

    B41:
        UnresolvedCall();
        Mysekai.NPCAvatarVoiceUtility.LoadTalkVoiceAssetBundle(/* … */);
        if (w8 != 0) goto B40;

    B42:
        UnresolvedCall();
        if (x20 == 0) goto B29;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();
        if (x20 == 0) goto B30;

    B24:
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;
        goto B45;

    B44:
        Mysekai.Talk.MySekaiTalkEngine.LoadTalkVoiceAssetBundle(/* … */);
        // cmp x21, x8
        if (ArmCondition.GE) goto B29;

    B45:
        CharacterUtility.ConvertGameCharacterUnitToCharacter2D(/* … */);
        if (w9 != 0) goto B44;
        UnresolvedCall();
        goto B44;

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public static void LookAtBody(long characterUnitId, long targetCharacterUnitId, float time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B36;

    B31:
        Mysekai.Talk.MySekaiTalkEngine.GetTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B13:
        if (x19 == 0) goto B23;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<NPCLookAtBodyWait>d__90>(/* … */);
        if (x21 == 0) goto B30;
        goto B29;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B36:
        UnresolvedCall();
        Mysekai.Talk.MySekaiTalkEngine.GetTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B3:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B5:
        if (w8 == 0) goto B22;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<PlayerLookAtBodyWait>d__89>(/* … */);
        if (x19 == 0) goto B30;

    B29:
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B22:
        UnresolvedCall();
        goto B6;

    B30:
        UnresolvedCall();
    }

    public static void LookAtCenter(long characterUnitId, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.Talk.MySekaiTalkEngine.GetCenterPosition(/* … */);
        if (x19 == 0) goto B10;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<NPCLookAtBodyWait>d__90>(/* … */);
        if (x20 == 0) goto B20;
        goto B24;

    B10:
        if (w8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B12:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<PlayerLookAtBodyWait>d__89>(/* … */);
        if (x19 == 0) goto B20;

    B24:
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B22;

    B20:
        UnresolvedCall();
    }

    public static void LookAtFixture(int characterUnitId, float time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitLookAtoFixture>d__66>(/* … */);
        if (x20 == 0) goto B9;
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B9:
        UnresolvedCall();
    }

    public static void LookAtToNpc(int fixtureId, int unitId, float time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B8:
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w20
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.FixtureController.LookAtToNpc);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public static void LookAtToPlayer(int fixtureId, float time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B8:
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w19
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.FixtureController.LookAtToPlayer);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask LoopUpdate(CancellationToken ct)
    {
        // Async MoveNext: 1112 bytes, 65 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.ExecuteElapsedCommands x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static IEnumerator NPCLocalRotateBodyWait(long characterUnitId, float amount, float time)
    {
        // Generated implementations: 6, 632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<NPCLocalRotateBodyWait>d__92>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private static IEnumerator NPCLookAtBodyWait(long characterUnitId, Vector3 targetPosition, float time)
    {
        // Generated implementations: 6, 600 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<NPCLookAtBodyWait>d__90>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public void OnClick()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x19 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:
        TailJumpIndirect(x2);
    }

    private void OnComplete()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.Talk.MySekaiTalkEngine.ExecuteElapsedCommands(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.UnLoadVoices);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarVoiceUtility.UnLoadVoices);

    B8:
        UnresolvedCall();
    }

    private void OnGesture(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // tst w8, w9
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.Talk.MySekaiTalkEngine.OnClick);
    }

    public static void PlayAnimation(long characterUnitId, string animationName, float delay, float animationSpeed, float animationBlendTime)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass79_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        // fcmp s10, #0.0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void PlayBgm(string label)
    {
        return;
    }

    public static void PlayFixtureGimmick(string gimmickName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x8 == 0) goto B8;

    B3:
        if (w9 != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B5:
        TailCall(Sekai.Mysekai.FixtureController.SwitchGimmickFixtureState);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public static UniTask PlayFixtureVoice(string cueName, int fixtureId)
    {
        // Async MoveNext: 1236 bytes, 78 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayFixtureVoiceInMysekai x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayFixtureVoiceInOutGame x1
        // Async call: Sekai.SoundManager.StopVoiceAll x1
        // Generated implementations: 2, 1248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayFixtureVoiceInMysekai(string cueName, int fixtureId)
    {
        // Async MoveNext: 2836 bytes, 185 blocks, 77 conditional branches.
        // Async call: CP.CRI.CriCore<object>.ExistsCueName x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.FixtureController.StartLipSync x2
        // Async call: Sekai.Mysekai.FixtureController.StopLipSync x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.SoundManager.PlayVoice x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 6, 3460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void PlayFixtureVoiceInOutGame(string cueName)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B21;

    B20:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.StopVoiceAll(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if (w0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B15;
        if (x21 == 0) goto B16;

    B12:
        if (x20 == 0) goto B19;

    B13:
        TailCall(Sekai.SoundManager.PlayVoice);

    B14:
        return;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B19:
        UnresolvedCall();
    }

    public static void PlaySe(string label)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySE);

    B4:
        UnresolvedCall();
    }

    private UniTask PlayTalk()
    {
        // Async MoveNext: 1700 bytes, 89 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: XLua.LuaTable.Get<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 1728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void PlayVoice(string assetName, string cueName, int characterUnitId)
    {
        // Async MoveNext: 1516 bytes, 96 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayVoiceInMysekai x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.PlayVoiceInOutGame x1
        // Async call: Sekai.SoundManager.StopVoiceAll x1
        // Generated implementations: 2, 1528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private static UniTask PlayVoiceInMysekai(string cueName, int characterUnitId)
    {
        // Async MoveNext: 3588 bytes, 232 blocks, 89 conditional branches.
        // Async call: CP.CRI.CriCore<object>.ExistsCueName x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeMouthState x4
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.FindNPCCharacter x1
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass69_0..ctor x1
        // Async call: Sekai.SoundManager.PlayVoice x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 8, 4516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask PlayVoiceInOutGame(string cueName, int characterUnitId)
    {
        // Async MoveNext: 3244 bytes, 201 blocks, 78 conditional branches.
        // Async call: CP.CRI.CriCore<object>.ExistsCueName x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Sekai.Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass68_0..ctor x1
        // Async call: Sekai.SoundManager.PlayVoice x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 8, 4156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void PlayVoiceOnFinish(NPCAvatarPresenter presenter, int characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x19 == 0) goto B8;
        Mysekai.NPCAvatarPresenter.ChangeMouthState(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        return;

    B18:
        UnresolvedCall();
    }

    private static IEnumerator PlayerLookAtBodyWait(float time, Vector3 targetPosition)
    {
        // Generated implementations: 6, 588 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<PlayerLookAtBodyWait>d__89>(/* … */);
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private static IEnumerator PlayerWaitLocalRotateBody(float amount, float time)
    {
        // Generated implementations: 6, 576 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<PlayerWaitLocalRotateBody>d__91>(/* … */);
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Reset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        UnresolvedCall();
        if (w8 == 0) goto B8;

    B3:
        if (x8 == 0) goto B5;

    B4:
        XLua.LuaEnv.Dispose(/* … */);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B4;
        goto B5;
    }

    public static void ResetDirection(int fixtureId, float time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B8:
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w19
        if (ArmCondition.NE) goto B13;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.FixtureController.ResetDirection);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public static void Rotate(long characterUnitId, int amount, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<NPCLocalRotateBodyWait>d__92>(/* … */);
        if (x21 == 0) goto B18;
        goto B22;

    B8:
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B10:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<PlayerWaitLocalRotateBody>d__91>(/* … */);
        if (x20 == 0) goto B18;

    B22:
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B20;

    B18:
        UnresolvedCall();
    }

    public static void ShowEmoticon(long characterUnitId, string name, float time, bool notPlaySe)
    {
        // Generated implementations: 1, 256 bytes total.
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
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowFixtureEffect(string effectName, float delay)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass80_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowFixtureEmoticon(int fixtureId, string name, float time, bool noPlaySe)
    {
        // Generated implementations: 1, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<>c__DisplayClass87_0>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public static void ShowTalkWindow()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x19 == 0) goto B10;

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:
        TailJumpIndirect(x2);
    }

    private static UniTask ShowTextAndPlayEndMotionAsync(string text)
    {
        // Async MoveNext: 1092 bytes, 65 blocks, 28 conditional branches.
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Skip()
    {
        TailCall(Sekai.Mysekai.Talk.MySekaiTalkEngine.Dispose);
    }

    public static void StopFixtureGimmick(string gimmickName, float delay)
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x9 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x9 == 0) goto B17;

    B6:
        if (w9 == 0) goto B10;
        if (w8 == 0) goto B11;

    B8:
        if (x20 != 0) goto B15;
        goto B12;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B15:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public static void Text(string text)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B3:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B8;
    }

    public static IEnumerator WaitClick()
    {
        // Generated implementations: 6, 484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitClick>d__51>(/* … */);
        return Result();
    }

    public static IEnumerator WaitLookAtBody(long characterUnitId, long targetCharacterUnitId, float time)
    {
        // Generated implementations: 6, 792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitLookAtBody>d__55>(/* … */);
        if (x21 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static IEnumerator WaitLookAtCenter(long characterUnitId, float time)
    {
        // Generated implementations: 6, 424 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitLookAtCenter>d__56>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static IEnumerator WaitLookAtoFixture(int characterUnitId, float time)
    {
        // Generated implementations: 6, 516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitLookAtoFixture>d__66>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static IEnumerator WaitRotate(long characterUnitId, int amount, float time)
    {
        // Generated implementations: 6, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitRotate>d__61>(/* … */);
        if (x21 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static IEnumerator WaitTime(float time, bool enableClickSkip)
    {
        // Generated implementations: 6, 844 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitTime>d__62>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public static IEnumerator WaitTimeOnAutoMode(float time)
    {
        // Generated implementations: 6, 964 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.Talk.MySekaiTalkEngine.<WaitTimeOnAutoMode>d__63>(/* … */);
        if (x19 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public IReadOnlyList<NPCAvatarPresenter> get_CharacterList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    // Generated implementations without a unique parent method: 19.
}
