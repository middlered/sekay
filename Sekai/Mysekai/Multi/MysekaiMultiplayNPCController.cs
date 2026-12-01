// Sekai.Mysekai.Multi.MysekaiMultiplayNPCController
namespace Sekai.Mysekai.Multi;

class MysekaiMultiplayNPCController
{
    public MysekaiMultiplayNPCController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    public bool CanTalkToNPC(NPCAvatarPresenter npc, string userId, out Vector3 avoidancePos)
    {
        Mysekai.Multi.MysekaiMultiplayNPCController.IsEnabledTalk(/* … */);
        if (x20 == 0) goto B7;
        if (w0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xe
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.get_IsTweeting);

    B4:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B7;
        _ = Mysekai.NPCAvatarPresenter.EnableTalk;
        if (w0 == 0) goto B7;
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.IsPlayerTalkingToNpc);

    B7:
        return Result();
    }

    private void CancelTalkRotation(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B9;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void CreateNPC(int characterUnitId, int categoryId, Vector3 position, Quaternion rotation, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiMultiplayNPCController.<>c__DisplayClass8_0>(/* … */);
        if (x21 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B22;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B22:
        UnresolvedCall();
        goto B23;

    B15:
        return;

    B16:

    B23:
        TailJumpIndirect(x5);

    B18:
        UnresolvedCall();
    }

    public void CreateNPC(int characterUnitId, int categoryId, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiMultiplayNPCController.<>c__DisplayClass7_0>(/* … */);
        if (x21 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B22;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B22:
        UnresolvedCall();
        goto B23;

    B15:
        return;

    B16:

    B23:
        TailJumpIndirect(x5);

    B18:
        UnresolvedCall();
    }

    public void ForceRemoveTalkingNPCData(string userId)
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
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B37;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B40;
        UnresolvedCall();
        Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(/* … */);

    B34:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        goto B41;

    B37:
        UnresolvedCall();
        goto B41;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HideNpcWithSpawnFlag(NPCAvatarPresenter npc, bool showsEffect)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiMultiplayNPCController.<>c__DisplayClass19_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.IsVisible;
        if (w0 == 0) goto B10;
        if (w19 == 0) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.ShowWarpEffect(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        return;

    B11:
        if (x21 == 0) goto B13;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.Hide);

    B13:
        UnresolvedCall();
    }

    private void InitNpcPlace(NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B22;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B9;

    B22:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;

    B23:
        return;

    B24:
        CallIndirect(x9);
        if (x0 == 0) goto B23;

    B14:
        if (x19 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B23;
        Mysekai.NPCAvatarPresenter.UpdateCurrentSiteType(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void InstantiateNPC(NetworkObject nobj, GameObject gameObject)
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
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x23 == 0) goto B25;
        Mysekai.AvatarDataStore.DisposeNPC(/* … */);
        if (x21 == 0) goto B25;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B35;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B8:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B9:
        _ = UnityEngine.Component.transform;
        Utility.AvatarUtility.SetupNPCAvatarView(/* … */);
        Mysekai.AvatarFactory.CreateNPCAvatarForMulti(/* … */);
        Mysekai.Multi.MysekaiMultiplayNPCController.InitNpcPlace(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B29;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B16;

    B29:
        UnresolvedCall();
        CallIndirect(x9);
        if (w0 == 0) goto B22;

    B19:
        if (x20 == 0) goto B25;
        Mysekai.NPCAvatarPresenter.Show(/* … */);
        goto B24;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        goto B9;

    B30:
        CallIndirect(x9);
        if (w0 != 0) goto B19;

    B22:
        if (x20 == 0) goto B25;
        Mysekai.NPCAvatarPresenter.Hide(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B24;
        Mysekai.MysekaiGateUtility.IsVisitingCharacterFromGate(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.NPCAvatarAIModel.ForceUpdateEntrySiteObjective(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private static bool IsCharacterStaying(Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B34:

    B35:
        if (w8 == 0) goto B18;

    B5:
        // fcmp s0, s14
        if (ArmCondition.MI) goto B19;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        goto B34;

    B18:
        UnresolvedCall();
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool IsEnabledTalk(NPCAvatarPresenter presenter, out Vector3 avoidancePos)
    {
        // Generated implementations: 1, 160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B150;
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

    B150:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiMultiplayNPCController.<>c__DisplayClass36_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B114;
        if (x0 == 0) goto B114;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x20 == 0) goto B114;
        if (x21 == 0) goto B114;
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B114;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B132;
        UnresolvedCall();

    B132:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B11;
        Mysekai.Multi.MysekaiMultiplayNPCController.IsCharacterStaying(/* … */);
        if (w0 == 0) goto B59;

    B11:
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B114;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B114;
        if (x21 == 0) goto B114;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B106;

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B135;
        goto B114;

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B114;

    B135:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        UnresolvedCall();
        if (w19 == 0) goto B33;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B32;
        goto B114;

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B114;

    B32:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        UnresolvedCall();

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B136;
        goto B114;

    B39:
        CallIndirect(x8);
        if (x0 == 0) goto B114;

    B136:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        UnresolvedCall();
        // cmp w19, #2
        if (ArmCondition.NE) goto B17;
        if (x21 != 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B114;
        if (x9 == 0) goto B138;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B140;
        if (ArmCondition.NE) goto B46;

    B138:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B62;
        goto B103;

    B51:
        if (x8 == 0) goto B92;
        if ((w8 & (1UL << 0)) == 0) goto B93;

    B53:
        if (w8 == 0) goto B94;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        goto B101;

    B59:
        goto B101;

    B140:
        CallIndirect(x9);
        if (x0 == 0) goto B103;

    B62:
        goto B64;

    B63:
        if (x21 == 0) goto B103;

    B64:
        if (x9 == 0) goto B68;

    B66:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B66;

    B68:
        UnresolvedCall();
        goto B70;

    B69:

    B70:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B143;
        if (x21 == 0) goto B104;
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B141;

    B77:

    B141:
        CallIndirect(x8);
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        Mysekai.MysekaiUtility.DrawRay(/* … */);
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.Multi.MysekaiMultiplayNPCController.IsCharacterStaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x21 != 0) goto B87;
        goto B98;

    B143:
        if (x21 == 0) goto B98;

    B87:
        if (x9 == 0) goto B144;

    B89:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B145;
        if (ArmCondition.NE) goto B89;

    B144:
        UnresolvedCall();
        goto B146;

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B53;

    B93:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B94:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B145:

    B146:
        CallIndirect(x8);

    B98:
        if (x20 != 0) goto B111;
        if (w19 == 0) goto B101;
        // cmp w19, #0xe
        if (ArmCondition.NE) goto B148;

    B101:

    B148:
        return Result();

    B103:
        UnresolvedCall();
        goto B105;

    B104:
        UnresolvedCall();

    B105:

    B106:
        if (x9 == 0) goto B110;

    B108:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B112;
        if (ArmCondition.NE) goto B108;

    B110:
        UnresolvedCall();
        goto B113;

    B111:
        UnresolvedCall();

    B112:

    B113:
        CallIndirect(x8);
        if (x0 != 0) goto B115;

    B114:
        UnresolvedCall();

    B115:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        UnresolvedCall();
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B87;
        goto B98;

    B128:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsNpcInTalkState(NPCAvatarPresenter npc)
    {
        if (x1 == 0) goto B4;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B3;
        return Result();

    B3:
        _ = Mysekai.NPCAvatarPresenter.EnableTalk;
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool IsPlayerTalkingToNpc(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool IsPlayerTalkingToNpc(int characterUnitId, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        // ccmp x8, #0, #4, ne
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        System.String.op_Equality(/* … */);
        // cmp x20, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public void NoticeLeave(string description, string iconFileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Mysekai.MysekaiUtility.DefaultNotice);
    }

    public UniTask OnInstantiateNPC(NetworkObject nobj, GameObject gameObject)
    {
        // Async MoveNext: 1184 bytes, 67 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.InstantiateNPC x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1288 bytes total.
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

    public void OnMessageReceiveNPCTalkEndRequest(NpcTalkRequestPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B43;
        Mysekai.Multi.MysekaiMultiplayNPCController.CancelTalkRotation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B40;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B40:
        UnresolvedCall();
        goto B41;

    B14:

    B41:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B43:
        return;

    B21:
        Mysekai.Multi.MysekaiMultiplayNPCController.IsPlayerTalkingToNpc(/* … */);
        if (w0 == 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B43;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B36;
        UnresolvedCall();
        Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(/* … */);

    B50:
        Mysekai.NPCAvatarPresenter.SetEnableSyncTransformRotate(/* … */);
        Mysekai.Multi.MysekaiMultiplayNPCController.SetTalkStateToTalkDataMembers(/* … */);
        return;

    B33:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public void OnMessageReceiveNPCTalkRequest(NpcTalkRequestPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B52;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B53;
        if (x9 == 0) goto B57;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B57:
        UnresolvedCall();
        goto B58;

    B14:

    B58:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B52;

    B21:
        Mysekai.Multi.MysekaiMultiplayNPCController.IsEnabledTalk(/* … */);
        if (w0 == 0) goto B71;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xe
        if (ArmCondition.NE) goto B25;
        _ = Mysekai.NPCAvatarPresenter.IsTweeting;
        if (w0 == 0) goto B71;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B70;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        Mysekai.PlayerAvatarView.ForceSetPosition(/* … */);

    B70:
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        Mysekai.NPCAvatarPresenter.SetEnableSyncTransformRotate(/* … */);
        Mysekai.Multi.MysekaiMultiplayNPCController.SetTalkStateToTalkDataMembers(/* … */);
        Mysekai.Multi.MysekaiMultiplayNPCController.RotateNpcTowardTalkingPlayer(/* … */);
        goto B61;

    B25:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.EQ) goto B71;
        _ = Mysekai.NPCAvatarPresenter.EnableTalk;
        if (w0 == 0) goto B71;
        Mysekai.Multi.MysekaiMultiplayNPCController.IsPlayerTalkingToNpc(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B71:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;

    B61:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B53;
        if (x9 == 0) goto B64;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B64:
        UnresolvedCall();
        goto B65;

    B50:

    B65:
        CallIndirect(x9);

    B52:
        return;

    B53:
        UnresolvedCall();
    }

    public void OnMessageReceiveNPCTalkResponse(NpcTalkResponsePayload payload)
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
        if (x0 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B40;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B37;
        if (w9 == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B37;
        Mysekai.ScreenLayerMysekaiMyRoom.GetButtonView(/* … */);
        if (x0 != 0) goto B18;
        goto B40;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B37;
        ScreenLayerMysekaiHome.GetButtonView(/* … */);
        if (x0 == 0) goto B40;

    B18:
        // cmp w11, w10
        if (ArmCondition.LO) goto B40;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B21;

    B40:
        return;

    B21:
        if ((x19 & (1UL << 32)) != 0) goto B23;
        TailCall(Sekai.Mysekai.CharacterTalkButton.ChangeStateCantTalkBalloon);

    B23:
        Mysekai.CharacterTalkButton.ChangeStateCantTalkBalloon(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        Mysekai.MysekaiPlayerTalkAction.OnClickPlayerTalkAction(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B44;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B44:
        UnresolvedCall();
        goto B45;

    B34:

    B45:
        CallIndirect(x9);
        if (x19 == 0) goto B37;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetEnableSyncTransformRotate);

    B37:
        UnresolvedCall();
    }

    public void OnReceiveNPCAITalkData(MysekaiNPCAvatarAITalkPayloadDictionary payload)
    {
        // Generated implementations: 1, 684 bytes total.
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
        if (x19 == 0) goto B16;
        _ = Mysekai.NPCHFSMController.EnableFileLog;
        if (w0 == 0) goto B37;
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.String.Join(/* … */);

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B39:
        Mysekai.NPCAvatarPresenter.ClearReceivedAITalkData(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x0 == 0) goto B6;
        Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataPayloadToNPCAvatarAITalkData(/* … */);
        if (x8 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.ApplyReceivedAITalkData(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B18:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnReceiveNPCFixtureTimelineCancelOccured(NPCFixtureTimelineCancelPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.CancelFixtureTimeline);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void OnReceiveNPCFixtureTimelineEndOccured(NPCFixtureTimelineOccuredPayload payload)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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

    B26:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiMultiplayNPCController.<>c__DisplayClass12_0>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B19;
        // cmp w8, #1
        if (x20 == 0) goto B32;
        if (ArmCondition.LT) goto B11;
        goto B24;

    B29:
        // cmp x25, x8
        if (ArmCondition.GE) goto B11;

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x22 == 0) goto B19;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B29;

    B32:
        if (ArmCondition.LT) goto B11;

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x22 == 0) goto B19;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 != 0) goto B19;
        // cmp x25, x8
        if (ArmCondition.LT) goto B34;

    B11:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B19;
        Mysekai.Timeline.NPCFixtureTimelineController.ChangeLoopFlag(/* … */);

    B17:
        return;

    B19:
        UnresolvedCall();
    }

    public void OnReceiveNPCFixtureTimelineOccured(NPCFixtureTimelineOccuredPayload payload, bool startedFixtureTimelineOccured = false)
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
        if (x0 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B24;
        // cmp w8, #1
        if (x22 == 0) goto B43;
        if (ArmCondition.LT) goto B17;
        goto B29;

    B40:
        // cmp x28, x8
        if (ArmCondition.GE) goto B17;

    B29:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x24 == 0) goto B24;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B40;
        UnresolvedCall();
        goto B40;

    B43:
        if (ArmCondition.LT) goto B17;

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.Int32.Parse(/* … */);
        if (x24 == 0) goto B24;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 != 0) goto B24;
        // cmp x21, x8
        if (ArmCondition.LT) goto B45;

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B49;
        Mysekai.NPCAvatarPresenter.MultiCreateImmediateFixtureTimelineForNPCAsync(/* … */);
        goto B21;

    B49:
        Mysekai.NPCAvatarPresenter.MultiCreateFixtureTimelineForNPCAsync(/* … */);

    B21:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B22:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnReceiveNPCTalkDataChanges(NPCTalkDataChangedPayload payload)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiTalkDataStore.SetTalkList);

    B10:
        UnresolvedCall();
    }

    public void OnReceiveNpcSpawnFlagsPayload(NpcSpawnFlagsPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        Mysekai.Multi.MysekaiMultiplayNPCController.HideNpcWithSpawnFlag(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        Mysekai.Multi.MysekaiMultiplayNPCController.ShowNpcWithSpawnFlag(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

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
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnReveiveNPCStateChanges(NPCStateChangedPayload payload)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.ChangeState);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void ProcessNpcVisibility(NPCAvatarPresenter npc, bool shouldShow, bool showsEffect)
    {
        if (w2 == 0) goto B2;
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.ShowNpcWithSpawnFlag);

    B2:
        TailCall(Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.HideNpcWithSpawnFlag);
    }

    private CancellationTokenSource RenewTalkRotationCts(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayNPCController.CancelTalkRotation(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void RotateNpcTowardTalkingPlayer(int characterId, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.IsInFixtureTimeline;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.Multi.MysekaiMultiplayNPCController.RenewTalkRotationCts(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiUtility.GetRotateTime(/* … */);
        if (x19 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        Mysekai.NPCAvatarPresenter.DoLookAtAsync(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetTalkStateToTalkDataMembers(NPCAvatarPresenter npc, bool isTalkStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B31;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B7;
        // cmp w24, w8
        if (ArmCondition.EQ) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x8, #0
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w19 == 0) goto B23;
        _ = Mysekai.NPCAvatarPresenter.ActionModel;
        if (x0 == 0) goto B6;
        if (x8 != 0) goto B7;
        goto B6;

    B23:
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #4
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B33;
        UnresolvedCall();
        Mysekai.MysekaiPlayerTalkAction.ChangeIdleState(/* … */);
        goto B7;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
        goto B35;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ShowAllNPCWarpEffect(CancellationToken token)
    {
        // Async MoveNext: 1904 bytes, 113 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ShowWarpEffect x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Generated implementations: 2, 1916 bytes total.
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

    public void ShowNpcWarpEffectAllImmediately()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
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
        Mysekai.NPCAvatarPresenter.ShowWarpEffectImmediately(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowNpcWithSpawnFlag(NPCAvatarPresenter npc, bool showsEffect)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.Multi.MysekaiMultiplayNPCController.<>c__DisplayClass18_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.IsVisible;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (w19 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.NPCAvatarPresenter.ShowWarpEffect(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B11:
        if (x21 == 0) goto B13;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.Show);

    B13:
        UnresolvedCall();
    }

    public void SyncNPCFixtureTimelineOccured()
    {
        if ((w8 & (1UL << 0)) != 0) goto B71;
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

    B71:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B76;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B50;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B50;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        if (x0 == 0) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B19;

    B17:
        if (w8 == 0) goto B47;

    B64:
        CP.LogUtility.LogError(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B65:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        Mysekai.NPCAvatarAITalkData.ConvertNPCAvatarAITalkDataPayloadToNPCAvatarAITalkData(/* … */);
        if (x8 == 0) goto B68;
        Mysekai.NPCAvatarPresenter.ApplyReceivedAITalkData(/* … */);

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B37;

    B33:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B36:

    B37:
        CallIndirect(x9);
        if (x8 == 0) goto B19;
        if (x10 == 0) goto B19;
        if (x9 == 0) goto B19;
        Mysekai.Multi.MysekaiMultiplayNPCController.OnReceiveNPCFixtureTimelineOccured(/* … */);
        goto B19;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        goto B17;

    B47:
        UnresolvedCall();
        goto B64;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:

    B50:
        return;

    B68:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B49;
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateTalkingNPC(int characterUnitId, string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
