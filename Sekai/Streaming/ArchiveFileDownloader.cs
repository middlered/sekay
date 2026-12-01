// Sekai.Streaming.ArchiveFileDownloader
namespace Sekai.Streaming;

class ArchiveFileDownloader
{
    public ArchiveFileDownloader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public IEnumerator GetFrames(string fileName)
    {
        // Generated implementations: 8, 1840 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator GetHeader()
    {
        // Generated implementations: 8, 1740 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public static string GetSubKeyPath(string subKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.Format);
    }

    private bool Load(Stream stream)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        CallIndirect(x9);
        CallIndirect(x9);
        if ((x0 & (1UL << 63)) != 0) goto B37;
        goto B33;

    B32:
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);
        CallIndirect(x9);
        if ((x0 & (1UL << 63)) != 0) goto B37;

    B33:
        CallIndirect(x9);
        // cmp x0, x21
        if (ArmCondition.GE) goto B37;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        Streaming.ReplayFrameDataCache.GetCache(/* … */);
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        ReplayFrameData.Read(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x8 == 0) goto B32;
        CallIndirect(x9);
        CallIndirect(x9);
        if ((x0 & (1UL << 63)) == 0) goto B33;

    B37:
        return Result();

    B38:
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    private bool LoadFrames(byte[] data, int dataLength)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        Streaming.ArchiveFileDownloader.Load(/* … */);
        if (x20 == 0) goto B10;

    B3:
        if (x9 == 0) goto B18;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B5;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);

    B10:
        if (x19 != 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B3;
        goto B10;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ArchiveHeader LoadHeader(string json)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void RemoveCacheFile(string subKeyPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = UnityEngine.Application.persistentDataPath;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.IO.Path.Combine(/* … */);
        System.IO.Directory.Exists(/* … */);
        if (w0 == 0) goto B11;
        System.IO.Directory.GetFiles(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B10:
        System.IO.File.Delete(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B10;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void RemoveCacheFile()
    {
        TailCall(Sekai.Streaming.ArchiveFileDownloader.RemoveCacheFile);
    }

    public void Setup(string subKey, string remoteAddress, bool enableCache)
    {
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.Format(/* … */);
        TailCall(Unresolved);
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.Format(/* … */);
        TailCall(Unresolved);
    }

    public Action<string> get_DiskFullErrorAction()
    {
        return Result();
    }

    public Action<ReplayFrameDataCache> get_FrameAction()
    {
        return Result();
    }

    public ArchiveHeader get_Header()
    {
        return Result();
    }

    public Action<ArchiveHeader> get_HeaderAction()
    {
        return Result();
    }

    public void set_DiskFullErrorAction(Action<string> value)
    {
        TailCall(Unresolved);
    }

    public void set_FrameAction(Action<ReplayFrameDataCache> value)
    {
        TailCall(Unresolved);
    }

    private void set_Header(ArchiveHeader value)
    {
        TailCall(Unresolved);
    }

    public void set_HeaderAction(Action<ArchiveHeader> value)
    {
        TailCall(Unresolved);
    }

}
