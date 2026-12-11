// Sekai.Streaming.DistributeReplayRecorder
namespace Sekai.Streaming;

class DistributeReplayRecorder
{
    public DistributeReplayRecorder()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ReplayWriteResult>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Add(ReplayFrameDataCache cache)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue);

    B4:
        UnresolvedCall();
    }

    public bool AddRecord(byte[] data, int dataLength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B12;
        if (w20 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, w20
        if (ArmCondition.LT) goto B12;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Streaming.ReplayFrameDataCache.GetCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool BeginSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        Streaming.DistributeReplayRecorder.PrepareFile(/* … */);
        Streaming.DistributeReplayRecorder.PrepareThread(/* … */);
        Streaming.DistributeReplayRecorder.set_IsFinised(/* … */);
        return Result();
    }

    private void ClearCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll);

    B4:
        UnresolvedCall();
    }

    private void EndSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public string GetFramesFilePath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.IO.Path.Combine);
    }

    public string GetHeaderFilePath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.IO.Path.Combine);
    }

    private ReplayFrameDataCache GetNextFrame(out int frameCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;
        if (x0 == 0) goto B8;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B8;

    B6:
        _ = Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.Count;
        return Result();

    B7:
        if (x0 != 0) goto B6;

    B8:
        UnresolvedCall();
    }

    private string GetUniqueTargetName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B19:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B22:
        // cmp w8, #4
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        _ = System.DateTime.Second;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B25:
        // cmp w8, #5
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B35:
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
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

    private bool PrepareFile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        ReplayUtility.GetReplayDirectoryPath(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B6;
        Streaming.DistributeReplayRecorder.GetUniqueTargetName(/* … */);
        if (w8 != 0) goto B5;
        goto B4;

    B6:
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        ReplayUtility.InitDirectory(/* … */);
        return Result();
    }

    private bool PrepareThread()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.ThreadStart>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.Thread>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        System.Threading.Thread.set_IsBackground(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.Thread.Start(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void QuitSession()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;
    }

    private void SaveFrameThread()
    {
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x8 == 0) goto B64;
        Streaming.DistributeReplayRecorder.SaveHeader(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.IO.Path.Combine(/* … */);
        System.IO.File.Open(/* … */);
        if (x0 == 0) goto B45;
        Streaming.DistributeReplayRecorder.GetNextFrame(/* … */);
        if (x0 == 0) goto B82;
        Streaming.DistributeReplayRecorder.SaveNextFrame(/* … */);
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);

    B82:
        // cmp w8, #0
        if (ArmCondition.LE) goto B29;
        // cmp w9, #2
        if (ArmCondition.NE) goto B30;
        goto B42;

    B29:
        if (w9 != 0) goto B42;

    B30:
        System.Threading.Thread.Sleep(/* … */);
        Streaming.DistributeReplayRecorder.GetNextFrame(/* … */);
        if (x0 == 0) goto B82;
        Streaming.DistributeReplayRecorder.SaveNextFrame(/* … */);
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);
        goto B82;

    B42:
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        if (x22 != 0) goto B46;
        goto B53;

    B45:
        if (x22 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x21 != 0) goto B65;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B56;
        if (w23 != 0) goto B84;

    B56:
        if (x20 == 0) goto B59;
        if (x8 == 0) goto B64;
        // cmp w9, #0
        goto B61;

    B59:
        if (x8 == 0) goto B64;

    B61:
        Streaming.DistributeReplayRecorder.set_IsFinised(/* … */);

    B84:
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B46;
        goto B53;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SaveHeader()
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.IO.Path.Combine(/* … */);
        UnityEngine.JsonUtility.ToJson(/* … */);
        TailCall(System.IO.File.WriteAllText);

    B6:
        return;
    }

    private int SaveNextFrame(FileStream file)
    {
        Streaming.DistributeReplayRecorder.GetNextFrame(/* … */);
        if (x0 == 0) goto B6;
        Streaming.DistributeReplayRecorder.SaveNextFrame(/* … */);
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);

    B6:
        return Result();
    }

    private void SaveNextFrame(FileStream file, ReplayFrameDataCache frame)
    {
        if (x8 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        if (x19 == 0) goto B16;
        CallIndirect(x9);
        // cmp x0, x9
        if (ArmCondition.LT) goto B9;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B16;
        Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>.RestoreCacheAll(/* … */);

    B9:
        if (x8 == 0) goto B16;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B16;
        ReplayFrameData.Write(/* … */);
        if (x19 == 0) goto B16;
        TailJumpIndirect(x2);

    B16:
        UnresolvedCall();
    }

    public bool Send(byte[] data, int dataLength)
    {
        TailCall(Sekai.Streaming.DistributeReplayRecorder.AddRecord);
    }

    public bool SetupSender(DistributeSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = System.DateTime.Now;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        UnresolvedCall();
        CallConstructor<Streaming.ArchiveHeader>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B21;
        System.Array.Clone(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 != 0) goto B23;

    B19:
        if (x20 != 0) goto B30;
        goto B8;

    B21:
        if (x20 == 0) goto B8;

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B23:
        System.Array.Clone(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 != 0) goto B31;

    B28:
        if (x20 != 0) goto B36;
        goto B8;

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B31:
        System.Array.Clone(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B38;
        goto B37;

    B36:

    B37:
        UnresolvedCall();
        Streaming.DistributeReplayRecorder.BeginSession(/* … */);
        return Result();

    B8:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void StartWaitForSessionFinish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B14;

    B13:
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B14:
        UnresolvedCall();
        _ = Streaming.RealTimeLiveTimeManager.Ticks;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;
    }

    private IEnumerator WaitForSessionFinish()
    {
        // Generated implementations: 7, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool get_CanSend()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        _ = Streaming.DistributeReplayRecorder.IsFinised;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        TailCall(UnityEngine.Behaviour.get_enabled);
    }

    private DistributeReplayRecorder.ThreadStatus get_CurrentThreadStatus()
    {
        return Result();
    }

    private ReplayWriteResult.State get_CurrentWriteState()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_FileSizeMax()
    {
        return Result();
    }

    public bool get_IsFinised()
    {
        System.Threading.Monitor.Enter(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B1:
        System.Threading.Monitor.Exit(/* … */);

    B2:
        if (x19 != 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B1;
        goto B2;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool get_IsOverLimit()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsReady()
    {
        return Result();
    }

    public string[] get_MusicCueAssetNames()
    {
        return Result();
    }

    public string[] get_StageDecorationAssetNames()
    {
        return Result();
    }

    public string get_StreamingLiveDataName()
    {
        return Result();
    }

    public string get_TargetName()
    {
        return Result();
    }

    public string[] get_TimelineAssetNames()
    {
        return Result();
    }

    public bool get_UniqueTargetName()
    {
        return Result();
    }

    private void set_CurrentThreadStatus(DistributeReplayRecorder.ThreadStatus value)
    {
        return;
    }

    private void set_CurrentWriteState(ReplayWriteResult.State value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void set_IsFinised(bool value)
    {
        System.Threading.Monitor.Enter(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B1:
        System.Threading.Monitor.Exit(/* … */);

    B2:
        if (x19 != 0) goto B4;
        return;

    B4:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B1;
        goto B2;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void set_IsOverLimit(bool value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    protected void set_IsReady(bool value)
    {
        return;
    }

    public void set_MusicCueAssetNames(string[] value)
    {
        TailCall(Unresolved);
    }

    public void set_StageDecorationAssetNames(string[] value)
    {
        TailCall(Unresolved);
    }

    public void set_StreamingLiveDataName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_TargetName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_TimelineAssetNames(string[] value)
    {
        TailCall(Unresolved);
    }

    public void set_UniqueTargetName(bool value)
    {
        return;
    }

}
