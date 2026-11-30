// Sekai.Streaming.VirtualLiveMessageAccepter
namespace Sekai.Streaming;

class VirtualLiveMessageAccepter
{
    public VirtualLiveMessageAccepter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool Accept(StreamingData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (w8 == 0) goto B6;
        // cmp x19, x22
        if (ArmCondition.NE) goto B17;
        goto B7;

    B6:
        UnresolvedCall();
        // cmp x19, x22
        if (ArmCondition.NE) goto B17;

    B7:
        // cmp w10, w9
        if (ArmCondition.HS) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        // cmp x8, x0
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B17;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Streaming.VirtualLiveMessageDataCache.GetCache(/* … */);
        if (x20 == 0) goto B18;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B17:
        // cmp x19, x22
        return Result();

    B18:
        UnresolvedCall();
    }

    private bool AcceptVirtualLiveMessag(VirtualLiveMessageData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Streaming.VirtualLiveMessageDataCache.GetCache(/* … */);
        if (x20 == 0) goto B8;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B7:
        // cmp x19, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void OnChangedApplicationPause(bool pause)
    {
        return;
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll);

    B4:
        UnresolvedCall();
    }

    public void OnPause(bool pause)
    {
        return;
    }

    private void OnPlaybackActionData(OtherRoomActionData data)
    {
        return;
    }

    private void OnPlaybackMessageData(OtherRoomMessageData data)
    {
        return;
    }

    public void OnReset()
    {
        return;
    }

    private void RestoreCacheAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll);

    B4:
        UnresolvedCall();
    }

    public bool SetupSubscribeAccepter()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B5;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        TailCall(Sekai.Streaming.VirtualLiveMessageAccepter.UpdateVirtualLiveMessag);
    }

    private void UpdateVirtualLiveMessag()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x20 == 0) goto B12;
        Streaming.VirtualLiveMessageAccepter.UpdateVirtualLiveMessag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Streaming.VirtualLiveMessageDataCache.RestoreCache(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateVirtualLiveMessag(VirtualLiveMessageData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #0xca
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #0xc9
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #0xc8
        if (ArmCondition.NE) goto B11;

    B6:
        _ = Streaming.VirtualLiveMessageData.Data;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        goto B10;

    B8:
        _ = Streaming.VirtualLiveMessageData.Data;
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;

    B10:
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public string get_AccepterName()
    {
        return Result();
    }

    private void set_AccepterName(string value)
    {
        TailCall(Unresolved);
    }

}
