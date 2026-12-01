// Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController
namespace Sekai.Mysekai.SomeCharacterCommunication;

class NPCAvatarSomeCharacterCommunicationLuaController
{
    static NPCAvatarSomeCharacterCommunicationLuaController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public NPCAvatarSomeCharacterCommunicationLuaController()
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

    public static void ChangeAnimation(long characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B23;

    B21:
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B18;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B23:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B18;
        // fcmp s9, #0.0
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public static void ChangeAnimationWithSuffixAsync(int characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime, int motionSuffixType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // fcmp s9, #0.0
        if (w8 == 0) goto B5;

    B2:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B6;

    B3:
        Mysekai.NPCAvatarPresenter.ChangeAnimationWithSuffixAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 != 0) goto B3;

    B6:
        return;
    }

    public static void ChangeNPCEye(long characterUnitId, string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B22;

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B5;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public static void ChangeNPCMouth(long characterUnitId, string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B22;

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B5;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B46;

    B44:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if (w8 == 0) goto B47;

    B45:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if (x0 != 0) goto B14;
        goto B43;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B14:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B19;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B43;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B19:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.HideCharacterEmoticons(/* … */);
        if (w8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B21:
        if (w8 == 0) goto B27;

    B22:
        // cmp w8, #0
        if (ArmCondition.LE) goto B28;

    B23:
        if (x0 != 0) goto B36;
        goto B40;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B27:
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.GT) goto B23;

    B28:
        if (w8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B30:
        if (w8 == 0) goto B35;

    B31:
        if (x0 != 0) goto B36;
        goto B40;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B35:
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B36:
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B40;
        if (x0 == 0) goto B43;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B43;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B40:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B43:
        UnresolvedCall();
    }

    public static void DisposeEnv()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B16;

    B12:
        if (x8 != 0) goto B17;

    B13:
        if (w8 == 0) goto B21;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B22;

    B19:
        XLua.LuaEnv.Dispose(/* … */);
        if (w8 != 0) goto B20;

    B5:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        goto B14;

    B22:
        UnresolvedCall();
        goto B28;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        goto B5;

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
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

    public static LuaTable GetCharacterUnitIds()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B39;

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if (w8 == 0) goto B40;

    B37:
        // cmp w10, #1
        if (ArmCondition.NE) goto B41;

    B5:
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B34;
        TailCall(XLua.LuaEnv.NewTable);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B40:
        UnresolvedCall();
        // cmp w10, #1
        if (ArmCondition.EQ) goto B5;

    B41:
        if (w9 == 0) goto B45;
        if (w8 == 0) goto B46;

    B43:
        if (x20 != 0) goto B44;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B34;
        XLua.LuaEnv.NewTable(/* … */);
        if (x19 == 0) goto B34;
        if (x0 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;

    B29:
        XLua.LuaTable.Set<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B29;
        goto B47;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        goto B43;

    B31:
        // cmp w8, #0
        if (ArmCondition.GT) goto B34;

    B47:
        return Result();

    B34:
        UnresolvedCall();
    }

    private string GetContent(MasterMysekaiCharacterTalkTogetherCommunication masterCommunication)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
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
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.TextAsset.get_text);

    B11:
        UnresolvedCall();
    }

    private void HideCharacterEmoticons()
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
        goto B12;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B10:
        UnresolvedCall();

    B11:

    B12:
        CallIndirect(x8);

    B13:
        if (x19 == 0) goto B40;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B13;

    B30:
        if (x20 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x19 != 0) goto B44;
        return;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:

    B44:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B31;
        goto B38;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void HideEmoticon(long characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B22;

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B5;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public static void InitializeEnv()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<XLua.LuaEnv>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void OnComplete()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnEndSomeCharacterCommunication()
    {
        TailCall(Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.HideCharacterEmoticons);
    }

    private UniTask Play(int id)
    {
        // Async MoveNext: 3384 bytes, 184 blocks, 67 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.Preserve x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Async call: XLua.LuaTable.Get<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 4, 3544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetUpAndPlayAsync(int characterUnitId, Action onCompleted)
    {
        // Async MoveNext: 2140 bytes, 133 blocks, 52 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTogetherCommunication x1
        // Async call: Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.GetContent x1
        // Async call: Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.SetupLuaEnv x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x2
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x2
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Generated implementations: 2, 2152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupLuaEnv(int id, string scenario)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<XLua.LuaEnv.CustomLoader>(/* … */);
        if (x22 == 0) goto B11;
        XLua.LuaEnv.AddLoader(/* … */);
        if (x0 == 0) goto B11;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B11;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B11;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B11;
        XLua.LuaEnv.DoString(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B11;
        XLua.LuaEnv.DoString(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public static void ShowEmoticon(long characterUnitId, string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B22;

    B20:
        if ((w9 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B5;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private UniTask WaitForEndLua(Action onEnd)
    {
        // Async MoveNext: 1132 bytes, 64 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static IEnumerator WaitTime(float time)
    {
        // Generated implementations: 6, 472 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static int get_ExecuteCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static bool get_IsDisposed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static void set_ExecuteCount(int value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_IsDisposed(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

}
