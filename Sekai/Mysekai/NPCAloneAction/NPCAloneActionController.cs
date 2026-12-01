// Sekai.Mysekai.NPCAloneAction.NPCAloneActionController
namespace Sekai.Mysekai.NPCAloneAction;

class NPCAloneActionController
{
    static NPCAloneActionController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public NPCAloneActionController()
    {
        TailCall(System.Object..ctor);
    }

    private static byte[] AssetBundleLoader(ref string filePath)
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

    public static void ChangeAnimation(int characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B20;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B10:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B16;
        // fcmp s9, #0.0
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B16;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B16;
        Mysekai.NPCAvatarPresenter.ChangeAnimation(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B10;

    B19:
        UnresolvedCall();
    }

    public static void ChangeAnimationWithSuffixAsync(int characterUnitId, string animName, float animationSpeed, bool playEndMotion, float animationBlendTime, int motionSuffixType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B19;
        goto B18;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B19:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;

    B10:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B15;
        // fcmp s9, #0.0
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarPresenter.ChangeAnimationWithSuffixAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B10;

    B18:
        UnresolvedCall();
    }

    public static void ChangeNPCEye(int characterUnitId, string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B20;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B11:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        Mysekai.NPCAvatarPresenter.ChangeEyePattern(/* … */);

    B7:
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;

    B19:
        UnresolvedCall();
    }

    public static void ChangeNPCMouth(int characterUnitId, string name)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B20;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B11:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern(/* … */);

    B7:
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;

    B19:
        UnresolvedCall();
    }

    private LuaEnv CreateStartLuaMethod(string scenario)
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Cysharp.Text.ZString.CreateUtf8StringBuilder(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Cysharp.Text.Utf8ValueStringBuilder.Clear(/* … */);
        Cysharp.Text.Utf8ValueStringBuilder.AppendFormat<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B60;
        CallIndirect(x9);
        System.Span<__Il2CppFullySharedGenericType>.op_Implicit(/* … */);
        Cysharp.Text.Utf8ValueStringBuilder.TryCopyTo(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B26;
        if (w8 != 0) goto B28;
        goto B27;

    B23:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (x20 == 0) goto B62;
        XLua.LuaEnv.DoString(/* … */);
        goto B39;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.LogError(/* … */);

    B39:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x0 == 0) goto B61;
        CallIndirect(x9);

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        if (x19 != 0) goto B59;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        return Result();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        goto B63;

    B61:
        UnresolvedCall();
        goto B63;

    B62:
        UnresolvedCall();

    B63:
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        goto B53;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask Execute(int characterUnitId, CancellationToken ct)
    {
        // Async MoveNext: 2180 bytes, 115 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.CreateStartLuaMethod x1
        // Async call: Sekai.Mysekai.NPCAloneAction.NPCAloneActionController.GetTextContent x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 2, 2192 bytes total.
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

    private static NPCAvatarPresenter FindNPCCharacter(long characterUnitId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public static int GetCurrentSiteType(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.get_CurrentSiteType);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static int GetPhenomenaId()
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

    private static ValueTuple<bool, Vector3> GetTargetPosition(long targetCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B10;

    B3:
        _ = Mysekai.NPCAvatarPresenter.Position;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 != 0) goto B3;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:

    B9:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private UniTask<string> GetTextContent(int characterUnitId, CancellationToken ct)
    {
        // Async MoveNext: 1196 bytes, 56 blocks, 19 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<object> x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiNPCAloneAction x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.TextAsset.get_text x1
        // Generated implementations: 2, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void HideEmoticon(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B20;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B11:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B7:
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;

    B19:
        UnresolvedCall();
    }

    public static void HideTweet(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B22;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B22:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B14;
        goto B21;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;

    B14:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x21 == 0) goto B21;
        Mysekai.EventDispatcher.Publish(/* … */);

    B7:
        return;

    B21:
        UnresolvedCall();
    }

    public static void InitializeEnv()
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
        UnresolvedCall();
        CallConstructor<XLua.LuaEnv>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<XLua.LuaEnv.CustomLoader>(/* … */);
        if (x19 == 0) goto B10;
        XLua.LuaEnv.AddLoader(/* … */);
        if (x0 == 0) goto B10;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B10;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B10;
        XLua.LuaEnv.DoString(/* … */);
        if (x0 == 0) goto B10;
        TailCall(XLua.LuaEnv.DoString);

    B10:
        UnresolvedCall();
    }

    private static bool IsEnableExecute()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsEnd(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 == 0) goto B6;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static void LookAtBody(int characterUnitId, int targetCharacterUnitId, int time)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B35;
        goto B39;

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
        if (x0 == 0) goto B39;

    B35:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        if (w8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;

    B10:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B30;
        if (w8 == 0) goto B40;
        Mysekai.NPCAloneAction.NPCAloneActionController.GetTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B30;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B22:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B10;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        Mysekai.NPCAloneAction.NPCAloneActionController.GetTargetPosition(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B15:
        if (w8 == 0) goto B33;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
    }

    public static IEnumerator LookAtPlayer(int characterUnitId, int time)
    {
        // Generated implementations: 6, 728 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private static IEnumerator NPCLookAtBodyWait(long characterUnitId, Vector3 targetPosition, float time)
    {
        // Generated implementations: 6, 764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private UniTask PlayAsync(int characterUnitId, CancellationToken ct)
    {
        // Async MoveNext: 1672 bytes, 83 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation<__Il2CppFullySharedGenericType> x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Debug.LogError x1
        // Async call: XLua.LuaTable.Get<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 1700 bytes total.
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

    public static void ShowEmoticon(int characterUnitId, string name, bool notPlaySe)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B20;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B20:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B11:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B7:
        return;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B18:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;

    B19:
        UnresolvedCall();
    }

    public static void ShowTweet(int characterUnitId, string text)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B22;
        goto B21;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B22:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B14;
        goto B21;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;

    B14:
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.NPCAloneAction.NPCAloneActionController.FindNPCCharacter(/* … */);
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x22 == 0) goto B21;
        Mysekai.EventDispatcher.Publish(/* … */);

    B7:
        return;

    B21:
        UnresolvedCall();
    }

    public static IEnumerator WaitLookAtBody(int characterUnitId, int targetCharacterUnitId, int time)
    {
        // Generated implementations: 6, 968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static IEnumerator WaitTime(int characterUnitId, float time, bool enableClickSkip)
    {
        // Generated implementations: 6, 516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

}
