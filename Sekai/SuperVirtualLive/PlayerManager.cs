// Sekai.SuperVirtualLive.PlayerManager
namespace Sekai.SuperVirtualLive;

class PlayerManager
{
    static PlayerManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        _ = ClientConfig.VirtualLive.AvatarFadeDistanceFar;
        _ = ClientConfig.VirtualLive.AvatarFadeDistanceNear;
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public PlayerManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B29;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B9:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B11:
        if (w8 == 0) goto B22;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B32;
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B30:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B22:
        UnresolvedCall();
        goto B12;

    B32:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private float CalcDot(Vector3 a, Vector3 b)
    {
        return Result();
    }

    private float CalcSqrMagnitude(Vector3 v)
    {
        return Result();
    }

    public void CreateOfflinePlayer()
    {
        // Generated implementations: 2, 228 bytes total.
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
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B91;
        goto B64;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B64;

    B91:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Avatar.AudienceAvatarInfo>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        if (w8 == 0) goto B70;
        if (x1 != 0) goto B72;
        goto B13;

    B70:
        UnresolvedCall();
        if (x1 != 0) goto B72;

    B13:
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<Multiplay.VirtualLiveAvatarInfoData>(/* … */);
        if (x27 == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B65;
        if ((w9 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B77;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B77;

    B27:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B79;

    B78:
        if ((w9 & (1UL << 0)) != 0) goto B79;

    B32:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B81;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B81;

    B37:
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B40;
        goto B41;

    B40:

    B41:
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        if (x21 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Avatar.AvatarInfoBase.Setup(/* … */);
        if (x0 == 0) goto B65;
        SuperVirtualLive.PlayerView.Setup(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();

    B61:
        if (x0 == 0) goto B65;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerManager.OnPlayerChangePlace(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();
    }

    public void CreatePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B33:
        UnresolvedCall();

    B23:
        if (x19 == 0) goto B26;
        CP.Realtime.Room.InstantiateNetworkObject(/* … */);
        goto B25;

    B7:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B26;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B25;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        goto B33;

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    public void CreateStreamLiveMultiPlayer(RoomBase room)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x19 == 0) goto B29;

    B33:
        CP.Realtime.Room.InstantiateNetworkObject(/* … */);
        goto B28;

    B13:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x19 == 0) goto B29;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B29;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B28;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        goto B33;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B15;

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B18;
        TailCall(UnityEngine.Object.Destroy);

    B18:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void DestroyAllPlayers()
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
        if (x0 == 0) goto B17;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B14:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FinalizeLive()
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        SuperVirtualLive.PlayerControllerBase.ReleaseUpdateProperty(/* … */);

    B2:
        UnresolvedCall();
        return;
    }

    public void FinalizeLobby()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B22;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.SetParent(/* … */);
        goto B5;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        UnresolvedCall();
        if (x0 == 0) goto B21;
        SuperVirtualLive.PlayerControllerBase.ReleaseUpdateProperty(/* … */);

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FinishJumpTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B18;
        SuperVirtualLive.LivePlayerController.FinishJumpTime(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B39;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B11:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        goto B6;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private Camera GetCamera()
    {
        // cmp w8, #3
        if (ArmCondition.EQ) goto B5;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailJumpIndirect(x2);

    B5:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return Result();

    B8:
        TailCall(UnityEngine.Camera.get_main);

    B9:
        UnresolvedCall();
    }

    public PlayerView GetPlayerView(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public void InitializeLive(StreamingLiveController controller)
    {
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.PlayerManager.DestroyAllPlayers);
    }

    public void InitializeLive(SuperVirtualLiveBaseController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B37:
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        if (x19 == 0) goto B22;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerName;
        SuperVirtualLive.PlayerView.UpdateNameLabel(/* … */);
        goto B5;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B23;

    B20:
        UnresolvedCall();
        goto B23;

    B21:
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InitializeLobby(LobbyControllerBase controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        SuperVirtualLive.PlayerManager.OnJoinLobby(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsBlockUser(string userIdText)
    {
        CP.TextUtility.StringToLong(/* … */);
        TailCall(Sekai.Utility.UserDataUtility.IsOwnBlockedUser);
    }

    public bool IsExistSittingBenchOtherPlayer(int benchId)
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
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x22 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B47;
        goto B22;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsExistSittingSwingOtherPlayer(int swingId)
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
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x22 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B28;

    B24:
        UnresolvedCall();
        goto B28;

    B25:
        UnresolvedCall();
        goto B28;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B47;
        goto B22;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsExistSittingSwingPlayer(int swingId)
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
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B21;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.NE) goto B5;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B25;

    B21:
        UnresolvedCall();
        goto B25;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B40;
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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B42;
        goto B19;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsMutedUserId(string userId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains);

    B4:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SuperVirtualLive.LivePlayerController.UpdateRotation);

    B2:
        return;
    }

    public void OnChangeLobbyStatus(string userId, PlayerPropertyConst.LobbyStatus lobbyStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B22;
        if (w9 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B15;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        SuperVirtualLive.LobbyPlayerHUD.SetupBusy(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        System.Int64.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B21;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void OnDestroyedPlayer(string userId, int viewId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B20;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B25;
        if (w9 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B20;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B10:
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B20;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B15:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w8, w21
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        SuperVirtualLive.PlayerManager.CreatePlayer(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void OnInstantiatedPlayer(AudienceAvatarInfo modelInfo, PlayerView playerView, NetworkView networkView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        SuperVirtualLive.PlayerView.Setup(/* … */);
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B11:
        if (x0 != 0) goto B17;
        goto B21;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B21;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B18:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerManager.OnPlayerChangePlace(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void OnInstantiatedPlayer(RoomBase room, PlayerView playerView, NetworkView networkView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B72;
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

    B72:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B46;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.SetParent(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AudienceAvatarInfo>(/* … */);
        if (x27 == 0) goto B46;
        _ = CP.Realtime.NetworkView.OwnerUserId;
        if (x24 == 0) goto B46;
        CP.Realtime.Room.GetPlayer(/* … */);
        SuperVirtualLive.RoomBase.GetAvatarInfo(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        if (x22 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B46;
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (w24 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        goto B51;

    B50:

    B51:
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w19 & (1UL << 0)) == 0) goto B30;
        if (x0 == 0) goto B46;
        MasterDataManager.GetSubGameCharacterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        goto B24;

    B30:
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);

    B24:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w25 & (1UL << 0)) == 0) goto B62;
        if (x0 == 0) goto B46;
        MasterDataManager.GetSubGameCharacterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterSubGameCharacterPenlightColorModel>(/* … */);
        goto B64;

    B62:
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);

    B64:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B46;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Avatar.AvatarInfoBase.Setup(/* … */);
        SuperVirtualLive.PlayerManager.OnInstantiatedPlayer(/* … */);
        return;

    B46:
        UnresolvedCall();
    }

    private void OnJoinLive(PlayerView playerView, bool isShowName)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.SuperVirtualLive.PlayerView.UpdateNameLabel);

    B2:
        UnresolvedCall();
    }

    private void OnJoinLobby(PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B36;
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        Multiplay.ScreenLayerVirtualLiveLobbyHUD.SetupPlayerName(/* … */);
        UnresolvedCall();
        goto B55;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);

    B55:
        SuperVirtualLive.PlayerView.ActivateGestureHandler(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        SuperVirtualLive.LobbyInputHandler.RegisterPlayerHandler(/* … */);
        if (x8 == 0) goto B36;
        // cmp w9, #1
        if (ArmCondition.NE) goto B31;
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        SuperVirtualLive.PlayerView.RefreshSitting(/* … */);
        goto B19;

    B53:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        if (x8 == 0) goto B36;

    B31:
        CP.TextUtility.StringToLong(/* … */);
        if (x0 == 0) goto B36;
        SuperVirtualLive.LobbyControllerBase.ChangeBlockStatus(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnLeaveLive(PlayerView playerView)
    {
        return;
    }

    private void OnLeaveLobby(PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B15;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B7:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        SuperVirtualLive.PlayerView.ActivateGestureHandler(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.SuperVirtualLive.LobbyInputHandler.UnregisterPlayerHandler);

    B13:
        UnresolvedCall();
    }

    public void OnPlayerChangeAvatar(string userId, AvatarInfoData avatarInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B13;
        Avatar.AvatarData.Build(/* … */);
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void OnPlayerChangePlace(string userId, PlayerPropertyConst.Place place)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        // cmp w20, #2
        if (ArmCondition.NE) goto B16;
        SuperVirtualLive.PlayerManager.OnJoinLobby(/* … */);

    B10:
        return;

    B11:
        // cmp w20, #3
        if (ArmCondition.NE) goto B10;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerName;
        if (x19 == 0) goto B17;
        SuperVirtualLive.PlayerView.UpdateNameLabel(/* … */);
        return;

    B16:
        SuperVirtualLive.PlayerManager.OnLeaveLobby(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void OnReceiveChat(string userid, string userName, string message, long speakTime)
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
        if (x0 == 0) goto B39;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B5:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B13:
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Debug.LogFormat(/* … */);
        if (w9 == 0) goto B43;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B37;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B20:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        Multiplay.VirtualLiveLobbyChatWindow.AddLog(/* … */);
        if (w9 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B29;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B26:
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // fcmp s0, s1
        if (ArmCondition.HI) goto B37;
        SuperVirtualLive.PlayerManager.ShowChatMessage(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnReceiveGesture(string userId, int gestureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w19, #1
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        SuperVirtualLive.PlayerView.SwingPenlights(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnReceiveItem(string userId, int itemId, Vector3 spawnPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerItem;
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Core.VirtualLive.AvatarManager.UseItem(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void OnReceiveJump(string userId, float power)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        SuperVirtualLive.PlayerView.Jump(/* … */);

    B7:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnReceiveLiveStamp(string userId, int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B24;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerStamp;
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B28;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B28:
        UnresolvedCall();
        goto B29;

    B21:

    B29:
        CallIndirect(x9);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnReceiveLobbyStamp(string userId, int stampId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B7:
        return;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B11:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Multiplay.ScreenLayerVirtualLiveLobbyHUD.ShowStamp(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    public void OnReceiveMessageItem(string userId, string userName, VirtualLiveCurrencyType currencyType, int quantity, string message, bool isAnonymous)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (w25 == 0) goto B10;

    B10:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Core.VirtualLive.AvatarManager.UseMessageItem(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void OnRestorePlayer(Player player)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B91;
        if (x0 == 0) goto B91;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B90;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B90;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B90;

    B9:
        if (x8 == 0) goto B91;
        if (x23 == 0) goto B90;
        if (x0 == 0) goto B90;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B91;
        // cmp w8, w21
        if (ArmCondition.EQ) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B91;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B18:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B23;
        // cmp w8, w21
        if (ArmCondition.NE) goto B24;
        goto B36;

    B23:
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.EQ) goto B36;

    B24:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B34;

    B30:
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:

    B34:
        Core.VirtualLive.PenlightColorData.Build(/* … */);
        if (x21 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B36:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B41;
        // cmp w8, w21
        if (ArmCondition.NE) goto B42;
        goto B54;

    B41:
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.EQ) goto B54;

    B42:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B48;
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        goto B52;

    B48:
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:

    B52:
        Core.VirtualLive.PenlightColorData.Build(/* … */);
        if (x21 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B54:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w21
        if (ArmCondition.EQ) goto B58;
        SuperVirtualLive.PlayerManager.OnPlayerChangePlace(/* … */);

    B58:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.EQ) goto B63;
        if (x0 == 0) goto B91;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B63:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w25
        if (ArmCondition.EQ) goto B68;
        if (x0 == 0) goto B91;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B68:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w24
        if (ArmCondition.EQ) goto B73;
        if (x0 == 0) goto B91;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B73:
        if (x0 == 0) goto B91;
        CP.Realtime.SyncProperty.Get<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w22
        if (ArmCondition.EQ) goto B78;
        if (x0 == 0) goto B91;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B78:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B83;
        // cmp w8, #2
        if (ArmCondition.NE) goto B90;
        if (x0 == 0) goto B91;
        _ = SuperVirtualLive.LobbyControllerBase.LobbyRoomBase;
        if (x0 != 0) goto B85;
        goto B90;

    B83:
        if (x0 == 0) goto B91;
        CallIndirect(x9);
        if (x0 == 0) goto B90;

    B85:
        SuperVirtualLive.RoomBase.GetAvatarInfo(/* … */);
        UnresolvedCall();
        CallConstructor<Avatar.AvatarData>(/* … */);
        if (x0 == 0) goto B91;
        UnresolvedCall();
        if (x0 == 0) goto B91;
        Avatar.AvatarData.CheckSameData(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B90;
        if (x0 == 0) goto B91;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B90:
        return;

    B91:
        UnresolvedCall();
    }

    public void OnUpdateAvatarMotion(string userId, MasterAvatarMotion motion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnUpdateCurrentArea(string userId, NavigationPropertyConst.AreaType areaType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnUpdateLeftPenlight(string userId, int id, bool isSub)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w20 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        Core.VirtualLive.PenlightColorData.Build(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B20:
        UnresolvedCall();
    }

    public void OnUpdateRightPenlight(string userId, int id, bool isSub)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w20 == 0) goto B13;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        Core.VirtualLive.PenlightColorData.Build(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B20:
        UnresolvedCall();
    }

    public void OnUpdateSittingBench(string userId, int benchId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnUpdateSittingSlide(string userId, bool isSlide)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B10:
        UnresolvedCall();
    }

    public void OnUpdateSittingSwing(string userId, int swingId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B7:
        return;

    B10:
        UnresolvedCall();
    }

    public void ResetPlayerObstacle()
    {
        return;
    }

    private void SetAlphaByCameraDistance(PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();

    B22:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B17;
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s0, s1
        // fcmp s0, #0.0
        goto B18;

    B17:

    B18:
        TailCall(Sekai.SuperVirtualLive.PlayerManager.SetPlayerAlpha);

    B21:
        UnresolvedCall();
    }

    public void SetMuteUserId(string userId, bool isMute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B8;
        if ((w21 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x8 == 0) goto B13;
        goto B12;

    B8:
        if (w21 == 0) goto B13;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B12:
        CallIndirect(x9);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SetPlayerAlpha(PlayerView playerView, float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void SetStreamingLiveAlphaByCameraDistance(PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.forward;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B13;

    B16:
        goto B18;

    B13:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B17;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B16;
        // fcmp s0, #0.0
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, #0.0
        goto B18;

    B17:

    B18:
        TailCall(Sekai.SuperVirtualLive.PlayerManager.SetPlayerAlpha);

    B19:
        UnresolvedCall();
    }

    public LivePlayerController SetupLivePlayerController(SuperVirtualLiveBaseController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LivePlayerController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x19 == 0) goto B9;
        CallIndirect(x9);
        if (x21 == 0) goto B9;
        SuperVirtualLive.PlayerControllerBase.BindUpdateProperty(/* … */);
        if (x0 == 0) goto B9;
        SuperVirtualLive.PlayerControllerBase.InitializeStatus(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public LobbyPlayerController SetupLobbyPlayerController(LobbyControllerBase controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LobbyPlayerController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x19 == 0) goto B7;
        _ = SuperVirtualLive.LobbyControllerBase.LobbyRoomBase;
        if (x20 == 0) goto B7;
        SuperVirtualLive.PlayerControllerBase.BindUpdateProperty(/* … */);
        if (x0 == 0) goto B7;
        SuperVirtualLive.PlayerControllerBase.InitializeStatus(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public void ShowChatMessage(string userId, string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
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
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Multiplay.ScreenLayerVirtualLiveLobbyHUD.ShowChatBalloon(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void StartJumpTime(JumpEvent jumpEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B19;
        SuperVirtualLive.LivePlayerController.StartJumpTime(/* … */);
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        SuperVirtualLive.PlayerView.StartJumpMode(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B25;

    B19:
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StartJumpTime(JumpTimeBehaviour.EventData jumpEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B19;
        SuperVirtualLive.LivePlayerController.StartJumpTime(/* … */);
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B15;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        SuperVirtualLive.PlayerView.StartJumpMode(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B20;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B25;

    B19:
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StartJumpTime(float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        SuperVirtualLive.LivePlayerController.StartJumpTime(/* … */);
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B18;
        SuperVirtualLive.PlayerView.StartJumpMode(/* … */);
        goto B6;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:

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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool TryGetPlayer(string userId, out PlayerView playerView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue);

    B4:
        UnresolvedCall();
    }

    public void UpdateAllNameLabel(bool isShowOtherPlayerName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        SuperVirtualLive.PlayerView.UpdateNameLabel(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateManager()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);

    B6:
        if (x0 == 0) goto B8;
        CallIndirect(x9);

    B8:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B17;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        goto B18;

    B13:
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (w8 != 0) goto B20;
        goto B19;

    B17:
        _ = UnityEngine.Camera.main;

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B84;
        if ((w8 & (1UL << 0)) == 0) goto B85;

    B22:
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.position;
        goto B29;

    B84:
        UnityEngine.GeometryUtility.CalculateFrustumPlanes(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B85:
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:

    B29:
        SuperVirtualLive.PlayerManager.UpdatePlayerDistance(/* … */);
        if (x0 == 0) goto B61;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B61;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B56;
        if (x0 == 0) goto B57;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        if (x8 == 0) goto B107;
        if ((w8 & (1UL << 0)) == 0) goto B45;
        UnityEngine.GeometryUtility.TestPlanesAABB(/* … */);
        goto B101;

    B45:

    B101:
        SuperVirtualLive.PlayerView.SetVisible(/* … */);
        SuperVirtualLive.PlayerView.UpdateView(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B104;
        if (x0 == 0) goto B59;
        Avatar.AudienceAvatar.UpdatePlayableAnimatorLevel(/* … */);

    B104:
        SuperVirtualLive.PlayerView.UpdateFloat(/* … */);
        if (x8 == 0) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B106;
        SuperVirtualLive.PlayerView.ChenckBenchDuplicate(/* … */);
        SuperVirtualLive.PlayerView.ChenckSwingDuplicate(/* … */);
        goto B32;

    B106:
        SuperVirtualLive.PlayerManager.SetAlphaByCameraDistance(/* … */);
        SuperVirtualLive.PlayerView.UpdateArea(/* … */);
        goto B32;

    B53:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B96:
        return;

    B107:
        UnresolvedCall();
        goto B60;

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;
        goto B97;

    B97:
        // cmp w1, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B96;
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateManagerOnStreaming(Vector3 playerAvatarStartPosition)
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
        if (w8 == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B129;
        goto B141;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B141;

    B129:
        if (w8 != 0) goto B131;
        UnresolvedCall();

    B131:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);

    B12:
        if (x0 == 0) goto B14;
        CallIndirect(x9);

    B14:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        CallIndirect(x9);
        goto B24;

    B19:
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B26;
        goto B25;

    B23:
        _ = UnityEngine.Camera.main;

    B24:
        if (w8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B106;
        if ((w8 & (1UL << 0)) == 0) goto B107;

    B28:
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Transform.position;
        goto B109;

    B106:
        UnityEngine.GeometryUtility.CalculateFrustumPlanes(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B107:
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();

    B108:

    B109:
        SuperVirtualLive.PlayerManager.UpdatePlayerDistance(/* … */);
        if (x0 == 0) goto B71;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B39;

    B133:

    B39:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B142;
        if (x8 == 0) goto B66;
        CP.TextUtility.StringToLong(/* … */);
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B54;
        UnityEngine.GeometryUtility.TestPlanesAABB(/* … */);
        goto B134;

    B54:

    B134:
        SuperVirtualLive.PlayerView.UpdateView(/* … */);
        SuperVirtualLive.PlayerView.UpdateFloat(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B138;
        SuperVirtualLive.PlayerView.SetVisible(/* … */);
        SuperVirtualLive.PlayerView.ChenckBenchDuplicate(/* … */);
        SuperVirtualLive.PlayerView.ChenckSwingDuplicate(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B133;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s12
        if (ArmCondition.LT) goto B39;
        if (x0 == 0) goto B122;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);
        goto B133;

    B138:
        SuperVirtualLive.PlayerManager.SetStreamingLiveAlphaByCameraDistance(/* … */);
        SuperVirtualLive.PlayerView.UpdateArea(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B140;
        SuperVirtualLive.PlayerView.SetVisible(/* … */);
        goto B39;

    B140:
        SuperVirtualLive.PlayerView.SetVisible(/* … */);
        goto B39;

    B63:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B141:
        return;

    B142:
        UnresolvedCall();
        goto B123;

    B66:
        UnresolvedCall();
        goto B123;

    B67:
        UnresolvedCall();
        goto B123;

    B68:
        UnresolvedCall();
        goto B123;

    B69:
        UnresolvedCall();
        goto B123;

    B70:
        UnresolvedCall();
        goto B123;

    B71:
        UnresolvedCall();

    B122:
        UnresolvedCall();

    B123:
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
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
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B141;
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdatePlayerDistance(Vector3 basePosition)
    {
        // Generated implementations: 1, 80 bytes total.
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

    B2:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        // cmp w8, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B62;
        if (x0 == 0) goto B61;
        _ = ApplicationLocalSettings.VirtualLiveLobbyVisibleAvatar;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B13;

    B6:
        // cmp w0, #1
        if (ArmCondition.EQ) goto B16;
        if (w0 != 0) goto B19;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B20;

    B11:
        if (x0 == 0) goto B61;
        _ = ApplicationLocalSettings.VirtualLiveVisibleAvatar;
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B20;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B20;

    B19:

    B20:
        if (x20 == 0) goto B61;
        UnresolvedCall();
        if (w0 == 0) goto B24;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);
        goto B25;

    B24:

    B25:
        if (x0 == 0) goto B61;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B61;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B28:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B64;
        if (x0 == 0) goto B65;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B63;
        if (w9 != 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B67;

    B39:
        if (x0 == 0) goto B66;
        UnresolvedCall();
        goto B28;

    B41:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        if (w8 == 0) goto B46;
        if (x21 == 0) goto B47;

    B44:
        if (x20 != 0) goto B50;
        goto B61;

    B46:
        UnresolvedCall();
        if (x21 != 0) goto B44;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B61;

    B50:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B61;
        goto B54;

    B52:
        // cmp w20, w21

    B53:
        if (x0 == 0) goto B61;

    B54:
        // cmp w20, w8
        if (ArmCondition.GE) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B61;
        if (x8 != 0) goto B52;

    B61:
        UnresolvedCall();

    B62:
        return;

    B63:
        UnresolvedCall();
        goto B68;

    B64:
        UnresolvedCall();
        goto B68;

    B65:
        UnresolvedCall();
        goto B68;

    B66:
        UnresolvedCall();
        goto B68;

    B67:
        UnresolvedCall();

    B68:
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B42;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public PlayerPropertyConst.Place get_HandlingPlace()
    {
        return Result();
    }

    public static PlayerManager get_Instance()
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

    public LobbyControllerBase get_LobbyController()
    {
        return Result();
    }

    public LobbyFieldView get_LobbyFieldView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public ILivePlayerController get_MyPlayer()
    {
        return Result();
    }

    public PlayerView get_MyPlayerView()
    {
        return Result();
    }

    public Action<string, bool> get_OnChangePlayerMute()
    {
        return Result();
    }

    public Transform get_PlayersParent()
    {
        return Result();
    }

    public Transform get_SpawnTransform()
    {
        return Result();
    }

    public void set_OnChangePlayerMute(Action<string, bool> value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
