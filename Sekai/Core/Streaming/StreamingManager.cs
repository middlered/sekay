// Sekai.Core.Streaming.StreamingManager
namespace Sekai.Core.Streaming;

class StreamingManager
{
    public StreamingManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static StreamingManager Create(Transform parent)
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

    private string CreateStreamingAddress(StreamingLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        _ = Core.Streaming.StreamingLiveController.MultiplayRoom;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B7:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        if ((w9 & (1UL << 0)) == 0) goto B7;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = Core.Streaming.StreamingLiveController.MultiplayRoom;
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B16:
        UnresolvedCall();
        goto B19;

    B17:
        if ((w9 & (1UL << 0)) == 0) goto B16;

    B18:

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.String.Format(/* … */);
        return Result();

    B22:
        UnresolvedCall();
    }

    private IEnumerator MonitorSubscribeManagerInitialized()
    {
        // Generated implementations: 6, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingManager.<MonitorSubscribeManagerInitialized>d__22>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private IMusicManipulator PlayMusic(Nullable<int> musicId, float startTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if (w9 == 0) goto B24;

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B18:
        return Result();

    B23:
        UnresolvedCall();
        if (w9 != 0) goto B22;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B16:
        if (x0 == 0) goto B14;
        _ = Core.Streaming.StreamingLiveController.MusicManipulator;
        return Result();

    B14:
        UnresolvedCall();
    }

    public void SetMuteAcceptors(bool isMute)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B18;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B18;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B20;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B20:
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B22:
        if (w8 == 0) goto B29;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;

    B24:
        if (w8 == 0) goto B32;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B3:
        return;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B27:
        if (x8 == 0) goto B4;
        if (w8 != 0) goto B23;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B30:
        if (x0 == 0) goto B4;
        Streaming.ReceiveStatusAccepter.SetMute(/* … */);
        if (w8 != 0) goto B25;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B33:
        if (x8 == 0) goto B4;
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(IResourceAdapter resourceAdapter, StreamingLiveController controller, string archiveAssetBundleName = "", int archiveChapterIndex = -1, float archiveStartSeconds = 0)
    {
        // Generated implementations: 19, 3632 bytes total.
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

    B78:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingManager.<>c__DisplayClass21_0>(/* … */);
        if (x20 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B77;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w27 & (1UL << 0)) != 0) goto B6;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        Core.Streaming.StreamingManager.SetupAssetbundleArchive(/* … */);

    B6:
        if (x21 == 0) goto B77;
        if (x9 == 0) goto B9;
        // cmp w13, w12
        if (ArmCondition.HS) goto B12;

    B9:
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B12:
        // cmp x11, x10
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        Core.Streaming.StreamingManager.CreateStreamingAddress(/* … */);
        if (x24 == 0) goto B77;
        Streaming.SubscribeSSEReceiver.SetAddress(/* … */);

    B16:
        Streaming.SubscribeManager.GetAccepter<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B77;
        Streaming.ReceiveMotionAccepter.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B77;
        UnresolvedCall();
        if (x0 == 0) goto B77;
        Streaming.ReceiveMotionAccepter.Play(/* … */);
        Streaming.SubscribeManager.GetAccepter<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B77;
        Streaming.ReceiveStatusAccepter.Setup(/* … */);
        if (x8 == 0) goto B77;
        if (x24 == 0) goto B77;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B77;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x28 != 0) goto B34;
        goto B77;

    B33:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x28 == 0) goto B77;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B77;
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
        CallConstructor<System.Action>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B77;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 != 0) goto B52;
        goto B77;

    B51:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B77;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B77;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 != 0) goto B60;
        goto B77;

    B59:
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B77;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B77;
        UnresolvedCall();
        Streaming.SubscribeManager.GetAccepter<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        Streaming.ReceiveSoundAccepter.SetVolume(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<Core.Streaming.StreamingManager.<MonitorSubscribeManagerInitialized>d__22>(/* … */);
        if (x20 == 0) goto B77;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B77:
        UnresolvedCall();
    }

    private bool SetupAssetbundleArchive(SubscribeReplayPlayer replayPlayer, string archiveAssetBundleName, int archiveChapterIndex, float archiveStartSeconds)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        UnresolvedCall();
        if (x22 == 0) goto B15;
        UnresolvedCall();
        // cmn w20, #1
        if (ArmCondition.EQ) goto B14;

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = Streaming.ReceiveUtility.BufferTime;
        if (x8 == 0) goto B3;
        // fcmp s0, s1
        CallIndirect(x9);

    B3:
        return;
    }

    private void UpdateBufferTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = Streaming.ReceiveUtility.BufferTime;
        if (x8 == 0) goto B3;
        // fcmp s0, s1
        CallIndirect(x9);

    B3:
        return;
    }

    private void WarnAcceptorUnavailableOnce()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B2:
        return;
    }

    public IMusicManipulator get_MusicManipulator()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Streaming.StreamingLiveController.get_MusicManipulator);

    B8:
        UnresolvedCall();
    }

    public SubscribeManager get_SubscribeManager()
    {
        return Result();
    }

    private void set_SubscribeManager(SubscribeManager value)
    {
        TailCall(Unresolved);
    }

}
