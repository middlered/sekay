// Sekai.Core.VirtualLive.AvatarManager
namespace Sekai.Core.VirtualLive;

class AvatarManager
{
    public AvatarManager()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B15;

    B12:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B3;

    B7:
        _ = System.Array.Length;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B12;

    B15:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;

    B3:
        UnresolvedCall();
    }

    public void ChangeOtherAvatarMotion(MasterAvatarMotion motion)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.ChangeMotion);

    B5:
        UnresolvedCall();
    }

    public void ChangeOtherPenlightColor(int colorId, float start, float end, float offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        if (x0 == 0) goto B7;
        Core.VirtualLive.FarAvatarGroup.ChangePenlightColor(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void ChangeOtherPenlightRandomColor(UnitType unitType, float start, float end, float offset)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.ChangePenlightRandomColor);

    B5:
        UnresolvedCall();
    }

    private UniTask DestroyEffectOnDead(GameObject effectObject)
    {
        // Async MoveNext: 1376 bytes, 88 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Core.VirtualLive.AvatarManager.DisposeEffect x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.ParticleSystem.IsAlive x1
        // Async call: UnityEngine.ParticleSystem.get_main x1
        // Async call: UnityEngine.ParticleSystem.MainModule.set_loop x1
        // Generated implementations: 3, 1504 bytes total.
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

    private void DisposeEffect(GameObject effectObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerItem;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        // cmp w8, #4
        if (ArmCondition.GT) goto B20;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B16;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        goto B17;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(UnityEngine.Object.Destroy);

    B16:
        Core.VirtualLive.AvatarManager.SpawnItemAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Destroy(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void EndAdjustRhythm()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.EndAdjustRhythm);

    B5:
        UnresolvedCall();
    }

    public void FinishActionTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B18;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B6;

    B18:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B19:
        if (x9 == 0) goto B20;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B20:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B21:
        CallIndirect(x9);
        if (x0 != 0) goto B19;

    B15:
        UnresolvedCall();

    B22:
        TailJumpIndirect(x2);
    }

    private void FinishFarAvatarJumpMode()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.FinishJumpMode);

    B5:
        UnresolvedCall();
    }

    public void FinishJumpTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Core.VirtualLive.FarAvatarGroup.FinishJumpMode(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        if (x9 == 0) goto B13;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B7;

    B13:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B14:
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    public void FinishPenlightTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B18;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B6;

    B18:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B19:
        if (x9 == 0) goto B20;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B20:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B21:
        CallIndirect(x9);
        if (x0 != 0) goto B19;

    B15:
        UnresolvedCall();

    B22:
        TailJumpIndirect(x2);
    }

    public void FinishShoutTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B18;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B6;

    B18:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B19:
        if (x9 == 0) goto B20;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B20:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B21:
        CallIndirect(x9);
        if (x0 != 0) goto B19;

    B15:
        UnresolvedCall();

    B22:
        TailJumpIndirect(x2);
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.AvatarManager.SetupFarAvatar(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        goto B9;

    B8:

    B9:
        Core.VirtualLive.AvatarManager.RelayoutStage(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        UnresolvedCall();
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.AI.NavMeshDataInstance.Remove(/* … */);
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnItemAction(int itemId, VirtualLiveCurrencyType currencyType)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B76;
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

    B76:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x21 == 0) goto B65;
        UnresolvedCall();
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        if (x0 == 0) goto B65;
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B6;
        goto B65;

    B72:
        CallIndirect(x9);
        if (x0 == 0) goto B65;

    B6:
        if (x9 == 0) goto B73;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B8;

    B73:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B20;
        goto B65;

    B74:
        CallIndirect(x9);
        if (x8 == 0) goto B65;

    B20:
        if (x8 == 0) goto B65;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B65;
        if (x9 == 0) goto B65;
        if (x9 == 0) goto B65;
        if (x0 == 0) goto B65;
        MasterDataManager.ExistsVirtualItemRelation(/* … */);
        // cmp w0, #0
        if ((w23 & (1UL << 0)) != 0) goto B29;
        goto B64;

    B28:
        if (w23 == 0) goto B64;

    B29:
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        VirtualLiveUtility.GetVirtualItemQuantity(/* … */);
        if (x0 == 0) goto B65;
        Core.VirtualLive.VirtualLiveController.TryGetConsumedResourceType(/* … */);
        if (w0 == 0) goto B64;
        // cmp w22, #2
        if (ArmCondition.EQ) goto B82;
        if (x8 == 0) goto B65;
        Core.VirtualLive.AvatarManager.UseCurrencyCache(/* … */);

    B82:
        UnresolvedCall();
        CallConstructor<UsedVirtualItemOrCheerMessage>(/* … */);
        System.Enum.ToString(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        if (x8 == 0) goto B65;
        // cmp w22, #3
        if (ArmCondition.NE) goto B39;
        if (x8 == 0) goto B65;
        if (x22 == 0) goto B65;
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        if (x8 == 0) goto B90;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B90;

    B39:

    B90:
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        UnresolvedCall();
        if (x8 == 0) goto B65;
        if (x22 == 0) goto B65;
        if (x9 != 0) goto B50;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B65;

    B50:
        if (x8 == 0) goto B65;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x21 == 0) goto B56;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        TimeUtility.GetCurrentTimestamp(/* … */);
        goto B64;

    B56:
        UnresolvedCall();
        CallConstructor<VirtualLiveHistory>(/* … */);
        if (x8 == 0) goto B65;
        if (x21 == 0) goto B65;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x8 == 0) goto B65;
        if (x8 == 0) goto B65;
        if (x0 == 0) goto B65;
        UnresolvedCall();

    B64:
        return;

    B65:
        UnresolvedCall();
    }

    public void OnMessageAction(int quantity, string message, bool isAnonymous, VirtualLiveCurrencyType currencyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        if (x0 == 0) goto B29;
        Core.VirtualLive.VirtualLiveController.TryGetConsumedResourceType(/* … */);
        if (w0 == 0) goto B28;
        if ((w22 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        System.Int64.ToString(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B14;
        Core.VirtualLive.VirtualLiveCheerMessageCanvas.SpawnMessage(/* … */);
        if (x0 == 0) goto B29;

    B14:
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B31;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B31:
        UnresolvedCall();
        goto B32;

    B20:

    B32:
        CallIndirect(x9);

    B39:
        Core.VirtualLive.AvatarManager.UseCurrencyCache(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void OnRecvOtherRoomAction(string userName, string userId, ActionParam action)
    {
        if (x0 == 0) goto B2;
        Core.VirtualLive.FarAvatarGroup.PlayAction(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void RelayoutStage(int stageId, bool isInit = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B78;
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

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B83;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        // cmp w22, w21
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B76;

    B14:

    B83:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B77;
        System.Int32.ToString(/* … */);
        AssetBundleNames.GetVirtualLiveNavMeshName(/* … */);
        System.Int32.ToString(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B86;
        goto B70;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B70;

    B86:
        _ = UnityEngine.AI.NavMeshDataInstance.valid;
        if (w0 == 0) goto B26;
        UnityEngine.AI.NavMeshDataInstance.Remove(/* … */);

    B26:
        UnityEngine.AI.NavMesh.AddNavMeshData(/* … */);
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        if (x9 == 0) goto B88;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B89;
        if (ArmCondition.NE) goto B30;

    B88:
        UnresolvedCall();
        CallIndirect(x9);
        if (x21 != 0) goto B35;
        goto B77;

    B89:
        CallIndirect(x9);
        if (x21 == 0) goto B77;

    B35:
        _ = UnityEngine.AI.NavMeshData.sourceBounds;
        if (x22 == 0) goto B77;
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
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        if (x0 == 0) goto B77;
        if (x9 == 0) goto B91;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B46;

    B91:
        UnresolvedCall();
        CallIndirect(x9);
        if (w20 != 0) goto B51;
        goto B70;

    B92:
        CallIndirect(x9);
        if (w20 == 0) goto B70;

    B51:
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x20 == 0) goto B77;
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B61;
        goto B77;

    B60:
        CallIndirect(x8);
        if (x8 == 0) goto B77;

    B61:
        if (x8 == 0) goto B77;
        if (x20 == 0) goto B77;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);

    B70:
        if (x0 == 0) goto B77;
        Core.VirtualLive.FarAvatarGroup.InitializeFarAvatars(/* … */);
        if (x23 == 0) goto B77;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;

    B74:
        if (x0 == 0) goto B77;
        Core.VirtualLive.FarAvatarGroup.Relayout(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B74;

    B76:
        return;

    B77:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, Transform parent)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    private void SetupFarAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.Setup);

    B6:
        UnresolvedCall();
    }

    private void SpawnItem(MasterVirtualItem virtualItem, Vector3 position, bool isMine)
    {
        Core.VirtualLive.AvatarManager.SpawnItemAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);
    }

    private UniTask SpawnItemAsync(MasterVirtualItem virtualItem, Vector3 position, bool isMine)
    {
        // Async MoveNext: 2520 bytes, 162 blocks, 56 conditional branches.
        // Async call: CP.CRI.CriCore<object>.ExistsCueName x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x1
        // Async call: Sekai.ApplicationLocalSettings.get_VirtualLiveItemSE x1
        // Async call: Sekai.AssetBundleNames.GetVirtualLiveItemBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObject_Old x1
        // Async call: Sekai.Core.VirtualLive.VirtualLiveStageSettings.GetItemSpawnParameter x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.VirtualLiveSoundDefine.GetVirtualLiveItemSEDefine x1
        // Async call: System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push x1
        // Async call: UnityEngine.GameObject.get_transform x4
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Async call: UnityEngine.Transform.get_localScale x1
        // Async call: UnityEngine.Transform.set_localRotation x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 2532 bytes total.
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

    public void StartActionTime(ActionTimeBehaviour.EventData actionTimeEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 != 0) goto B26;
        goto B19;

    B25:
        CallIndirect(x9);
        if (x19 == 0) goto B19;

    B26:
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B27;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B6;

    B27:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B28:
        TailJumpIndirect(x3);

    B19:
        UnresolvedCall();
    }

    public void StartActionTime(ActionTimeEvent actionTimeEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 != 0) goto B26;
        goto B19;

    B25:
        CallIndirect(x9);
        if (x19 == 0) goto B19;

    B26:
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B27;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B6;

    B27:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B28:
        TailJumpIndirect(x3);

    B19:
        UnresolvedCall();
    }

    public void StartAdjustRhythm()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.StartAdjustRhythm);

    B5:
        UnresolvedCall();
    }

    private void StartFarAvatarJumpMode(float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite, float cpuRandomTimeMin, float cpuRandomTimeMax, float autoJumpRandomness)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.FarAvatarGroup.StartJumpMode);

    B5:
        UnresolvedCall();
    }

    public void StartJumpTime(JumpEvent jumpEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        Core.VirtualLive.FarAvatarGroup.StartJumpMode(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B15;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B15:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B16:
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    public void StartJumpTime(JumpTimeBehaviour.EventData jumpEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x0 == 0) goto B13;
        Core.VirtualLive.FarAvatarGroup.StartJumpMode(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B15;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B15:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B16:
        TailJumpIndirect(x3);

    B13:
        UnresolvedCall();
    }

    public void StartPenlightTime(PenlightTimeBehaviour.EventData penlightTimeEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 != 0) goto B26;
        goto B19;

    B25:
        CallIndirect(x9);
        if (x19 == 0) goto B19;

    B26:
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B27;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B6;

    B27:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B28:
        TailJumpIndirect(x3);

    B19:
        UnresolvedCall();
    }

    public void StartPenlightTime(PenlightTimeEvent penlightTimeEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 != 0) goto B26;
        goto B19;

    B25:
        CallIndirect(x9);
        if (x19 == 0) goto B19;

    B26:
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B27;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B6;

    B27:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B28:
        TailJumpIndirect(x3);

    B19:
        UnresolvedCall();
    }

    public void StartShoutTime(ShoutTimeBehaviour.EventData shoutTimeEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B19;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B6;

    B19:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B20:
        if (x9 == 0) goto B21;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B11;

    B21:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B22:
        CallIndirect(x9);
        if (x0 != 0) goto B20;

    B15:
        UnresolvedCall();

    B23:
        TailJumpIndirect(x3);
    }

    private void ThrowItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 spawnPosition, bool isMine)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (w19 == 0) goto B13;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B14;
        _ = ApplicationLocalSettings.VirtualLiveItemSE;
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.PlaySEOneShot(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarBehaviour.EventData timelineEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B20;
        Core.VirtualLive.FarAvatarGroup.UpdateRhythm(/* … */);

    B7:
        return;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarEvent performanceEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B7;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B20;
        Core.VirtualLive.FarAvatarGroup.UpdateRhythm(/* … */);

    B7:
        return;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
    }

    public void UpdateVirtualLiveAisac(AisacKey aisacKey, float volume, float duration)
    {
        // Generated implementations: 1, 232 bytes total.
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
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x21 == 0) goto B15;
        // cmp w22, w8
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B20;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x21 == 0) goto B15;

    B20:
        // cmp w22, w8
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void UpdateVirtualLiveGayaCheer(float volume, float duration)
    {
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac);
    }

    public void UpdateVirtualLiveGayaCheerBuzzAndClap(float volume, float duration)
    {
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac);
    }

    public void UpdateVirtualLiveGayaNormal(float volume, float duration)
    {
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac);
    }

    public void UpdateVirtualLiveGayaNormalBuzzAndClap(float volume, float duration)
    {
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac);
    }

    private void UseCurrencyCache(VirtualLiveCurrencyType currencyType, int costJewel, int costVirtualCoin)
    {
        // cmp w1, #1
        if (ArmCondition.GT) goto B14;
        if (w1 == 0) goto B19;
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B7;

    B13:
        return;

    B14:
        // cmp w1, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w1, #3
        if (ArmCondition.NE) goto B22;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        return;

    B19:
        if (x8 == 0) goto B7;
        if (ArmCondition.GE) goto B21;
        return;

    B21:
        return;

    B7:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UseItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 spawnPosition, bool isMine)
    {
        if (x1 == 0) goto B8;
        _ = MasterVirtualItem.EffectExpressionType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        if (w0 != 0) goto B13;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ThrowItem);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        Core.VirtualLive.AvatarManager.SpawnItemAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B13:
        return;

    B8:
        UnresolvedCall();
    }

    public void UseMessageItem(VirtualLiveCurrencyType currencyType, string userName, string userId, string message, int quantity, bool isForce, bool isMine = false)
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if ((w26 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B7;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerMessage;
        if (w0 == 0) goto B6;

    B3:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveCheerMessageCanvas.SpawnMessage);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public FarAvatarGroup get_FarAvatarGroup()
    {
        return Result();
    }

    private void set_FarAvatarGroup(FarAvatarGroup value)
    {
        TailCall(Unresolved);
    }

}
