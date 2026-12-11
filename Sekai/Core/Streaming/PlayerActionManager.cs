// Sekai.Core.Streaming.PlayerActionManager
namespace Sekai.Core.Streaming;

class PlayerActionManager
{
    public PlayerActionManager()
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
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector3 CalcSpawnPosition(Vector3 landingPosition, Nullable<Vector3> spawnPositionOverride)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B15;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B12;
        goto B15;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:

    B15:
        return Result();
    }

    public static PlayerActionManager Create(Transform parent)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask DestroyEffectOnDead(string itemBundleName, GameObject effectObject)
    {
        // Async MoveNext: 1388 bytes, 88 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Core.Streaming.PlayerActionManager.DisposeEffect x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.ParticleSystem.IsAlive x1
        // Async call: UnityEngine.ParticleSystem.get_main x1
        // Async call: UnityEngine.ParticleSystem.MainModule.set_loop x1
        // Generated implementations: 3, 1516 bytes total.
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

    private void DisposeEffect(string itemBundleName, GameObject effectObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B17;
        _ = ApplicationLocalSettings.VirtualLiveOtherPlayerItem;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        // cmp w8, #5
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B13;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        goto B14;

    B13:
        Core.Streaming.PlayerActionManager.SpawnItem(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.Destroy(/* … */);
        Core.Streaming.PlayerActionManager.UnloadItemBundle(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void Release()
    {
        return;
    }

    public void Setup(Vector3 spawnItemPositionOffset)
    {
        Core.Streaming.PlayerActionManager.SetupStamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        return;
    }

    private void SetupItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);
    }

    private void SetupStamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B19;
        UnityEngine.Transform.SetParent(/* … */);
        Core.VirtualLive.StampViewBase.Setup(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (ArmCondition.NE) goto B3;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B19;
        UnityEngine.Transform.SetParent(/* … */);
        Core.VirtualLive.StampViewBase.Setup(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (ArmCondition.NE) goto B11;
        return;

    B19:
        UnresolvedCall();
    }

    private void SpawnItem(MasterVirtualItem virtualItem, Vector3 position, bool isMine)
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
        if ((w21 & (1UL << 0)) != 0) goto B4;
        // cmp w8, #5
        if (ArmCondition.GE) goto B68;

    B4:
        if (x19 == 0) goto B46;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetVirtualLiveItemBundleName(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B61;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;

    B24:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x0 == 0) goto B46;
        UnityEngine.Transform.set_localRotation(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x0 == 0) goto B46;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.localScale;
        if (x24 == 0) goto B46;
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B44;
        Core.Streaming.PlayerActionManager.DestroyEffectOnDead(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B46;
        _ = ApplicationLocalSettings.VirtualLiveItemSE;
        if (w0 == 0) goto B61;
        VirtualLiveSoundDefine.GetVirtualLiveItemSEDefine(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if (w0 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B68:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();
        if (x20 == 0) goto B46;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);

    B61:
        return;

    B44:
        if (x0 == 0) goto B46;
        UnresolvedCall();
        Core.Streaming.PlayerActionManager.DestroyEffectOnDead(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B46:
        UnresolvedCall();
    }

    public void SpawnOtherRoomStamp(MasterStampModel masterStamp, Vector3 position, Transform cameraTransform, GyroCamera gyroCamera, Action onPlayEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x24 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        Core.Streaming.StampView.PlayAsOtherPlayer(/* … */);
        Core.VirtualLive.StampViewBase.add_OnEndHandler(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SpawnPenlightTalkStamp(int colorId, Vector3 position, Transform cameraTransform, PlayerView playerView, GyroCamera gyroCamera, Action onPlayEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x25 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        Core.Streaming.StampView.PlayAsOtherPlayerPenlightTalk(/* … */);
        Core.VirtualLive.StampViewBase.add_OnEndHandler(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SpawnStamp(MasterStampModel masterStamp, Vector3 position, Transform cameraTransform, PlayerView playerView, GyroCamera gyroCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x24 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        Core.Streaming.StampView.PlayAsOtherPlayer(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SpawnStamp(string stampName, int balloonId, Vector3 position, Transform cameraTransform, PlayerView playerView, GyroCamera gyroCamera, Action onPlayEnd)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x25 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        Core.Live.LiveAssetBundleUtility.GetStampBalloonNameFromCache(/* … */);
        Core.Streaming.StampView.PlayAsOtherPlayer(/* … */);
        Core.VirtualLive.StampViewBase.add_OnEndHandler(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void ThrowItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 landingPosition, bool isMine, Nullable<Vector3> spawnPositionOverride)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B16;
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B24;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B21:
        Core.Streaming.PlayerActionManager.CalcSpawnPosition(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B16;
        Core.VirtualLive.ItemBall.Setup(/* … */);
        Core.VirtualLive.ItemBall.ThrowItem(/* … */);
        if (w19 == 0) goto B24;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        _ = ApplicationLocalSettings.VirtualLiveItemSE;
        if (w0 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySEOneShot(/* … */);

    B24:
        return;

    B16:
        UnresolvedCall();
    }

    private void UnloadItemBundle(ref string itemBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();

    B1:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        TailCall(Unresolved);
    }

    public void UseItem(MasterVirtualItem virtualItem, Vector3 throwPosition, Vector3 landingPosition, bool isMine, Nullable<Vector3> spawnPositionOverride)
    {
        if (x1 == 0) goto B8;
        _ = MasterVirtualItem.EffectExpressionType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B11;
        if (w0 != 0) goto B18;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.ThrowItem);

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        Core.Streaming.PlayerActionManager.CalcSpawnPosition(/* … */);
        TailCall(Sekai.Core.Streaming.PlayerActionManager.SpawnItem);

    B18:
        return;

    B8:
        UnresolvedCall();
    }

}
