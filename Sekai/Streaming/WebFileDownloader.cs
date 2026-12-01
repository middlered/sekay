// Sekai.Streaming.WebFileDownloader
namespace Sekai.Streaming;

class WebFileDownloader
{
    static WebFileDownloader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = UnityEngine.Application.persistentDataPath;
        TailCall(Unresolved);
    }

    public WebFileDownloader(string remoteAddress, string filePath, bool enableCache = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.IO.Path.Combine(/* … */);
        TailCall(Unresolved);

    B8:
        return Result();
    }

    private bool CheckCache()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return Result();

    B3:
        TailCall(System.IO.File.Exists);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        CP.Serialize.ExpandableByteBufferCache.RestoreCache(/* … */);
        TailCall(Unresolved);

    B2:
        return;
    }

    private IEnumerator Download(string url)
    {
        // Generated implementations: 7, 1780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Streaming.WebFileDownloader.<Download>d__48>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool IsCacheFileExists()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(System.IO.File.Exists);
    }

    private static bool IsDiskFull(Exception ex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B21;
        // cmp x10, x8
        if (ArmCondition.EQ) goto B23;

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B16;
        TailCall(System.String.Contains);

    B7:

    B22:
        return Result();

    B23:
        // cmp w10, w8
        if (ArmCondition.HI) goto B26;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B22;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B22;
        goto B21;

    B26:
        // cmp w10, w11
        if (ArmCondition.EQ) goto B22;
        // cmp w10, w11
        if (ArmCondition.EQ) goto B22;
        goto B21;

    B16:
        UnresolvedCall();
    }

    public bool LoadFromCache(string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = System.Text.Encoding.UTF8;
        System.IO.File.ReadAllText(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        System.IO.File.OpenRead(/* … */);
        if (x0 == 0) goto B31;
        if (x8 == 0) goto B20;
        CallIndirect(x9);
        if (x19 == 0) goto B21;
        CP.ExpandableByteBuffer.Read(/* … */);
        if (x20 != 0) goto B10;
        goto B17;

    B31:
        if (x20 == 0) goto B17;

    B10:
        if (x9 == 0) goto B32;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B12;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B17:
        if (x19 != 0) goto B19;
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B10;
        goto B17;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator StartDownload(Action<WebFileDownloader.ResultStatus> callback)
    {
        // Generated implementations: 6, 508 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Streaming.WebFileDownloader.<StartDownload>d__45>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public IEnumerator StartDownloadBinary(Action<WebFileDownloader.ResultStatus> callback)
    {
        // Generated implementations: 6, 248 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Streaming.WebFileDownloader.<StartDownloadBinary>d__44>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    public IEnumerator StartDownloadText(Action<WebFileDownloader.ResultStatus> callback)
    {
        // Generated implementations: 6, 256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Streaming.WebFileDownloader.<StartDownloadText>d__43>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void WriteCache(string path)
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
        UnresolvedCall();
        CallConstructor<System.IO.FileInfo>(/* … */);
        if (x21 == 0) goto B45;
        _ = System.IO.FileInfo.Directory;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B108;
        _ = System.IO.FileInfo.Directory;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        System.IO.Directory.CreateDirectory(/* … */);

    B108:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.IO.StreamWriter>(/* … */);
        if (x21 == 0) goto B110;
        CallIndirect(x9);
        if (x22 == 0) goto B17;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);

    B17:
        if (x21 != 0) goto B58;
        if (w23 == 0) goto B44;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.Serialize.ExpandableByteBufferCache.GetCacheHolder(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x9 == 0) goto B48;
        if (x9 == 0) goto B49;
        if (x22 == 0) goto B50;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.Rewind(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B54;
        CP.TExpandableBuffer<__Il2CppFullySharedGenericType>.CopyFrom(/* … */);
        System.IO.File.Open(/* … */);
        if (x0 == 0) goto B55;
        CallIndirect(x9);
        if (x21 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x20 != 0) goto B56;

    B43:
        CP.CacheHolder<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B53;

    B44:
        return;

    B45:
        UnresolvedCall();
        goto B105;

    B46:
        UnresolvedCall();
        goto B105;

    B47:
        UnresolvedCall();
        goto B105;

    B48:
        UnresolvedCall();
        goto B105;

    B49:
        UnresolvedCall();
        goto B105;

    B50:
        UnresolvedCall();
        goto B105;

    B51:
        UnresolvedCall();
        goto B105;

    B52:
        UnresolvedCall();
        goto B105;

    B53:
        UnresolvedCall();
        goto B105;

    B54:
        UnresolvedCall();
        goto B105;

    B55:
        UnresolvedCall();
        goto B105;

    B56:
        UnresolvedCall();
        goto B105;

    B57:
        UnresolvedCall();
        goto B105;

    B110:
        UnresolvedCall();
        goto B105;

    B58:
        UnresolvedCall();
        goto B105;
        goto B91;
        goto B91;
        goto B91;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B91;
        // cmp w22, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B10;
        goto B17;

    B80:
        UnresolvedCall();
        goto B97;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        // cmp w22, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B35;
        goto B42;

    B87:
        UnresolvedCall();
        goto B93;
        goto B91;
        goto B92;
        goto B91;

    B91:
        goto B97;

    B92:

    B93:
        // cmp w22, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B43;

    B96:
        UnresolvedCall();

    B97:
        // cmp w22, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        Streaming.WebFileDownloader.IsDiskFull(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B106;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return;

    B104:
        UnresolvedCall();
        UnresolvedCall();

    B105:

    B106:
        UnresolvedCall();
        UnresolvedCall();

    B107:
        UnresolvedCall();
        UnresolvedCall();
    }

    public byte[] get_Data()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_DataLength()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_EnableCache()
    {
        return Result();
    }

    public string get_Error()
    {
        return Result();
    }

    public string get_FilePath()
    {
        return Result();
    }

    public string get_LocalFilePath()
    {
        return Result();
    }

    public string get_RemoteAddress()
    {
        return Result();
    }

    public string get_RemoteFilePath()
    {
        return Result();
    }

    public WebFileDownloader.ResultStatus get_Result()
    {
        return Result();
    }

    public string get_Text()
    {
        return Result();
    }

    private void set_EnableCache(bool value)
    {
        return;
    }

    private void set_Error(string value)
    {
        TailCall(Unresolved);
    }

    private void set_FilePath(string value)
    {
        TailCall(Unresolved);
    }

    private void set_LocalFilePath(string value)
    {
        TailCall(Unresolved);
    }

    private void set_RemoteAddress(string value)
    {
        TailCall(Unresolved);
    }

    private void set_RemoteFilePath(string value)
    {
        TailCall(Unresolved);
    }

    private void set_Result(WebFileDownloader.ResultStatus value)
    {
        return;
    }

    private void set_Text(string value)
    {
        TailCall(Unresolved);
    }

}
