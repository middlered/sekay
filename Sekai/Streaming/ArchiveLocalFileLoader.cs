// Sekai.Streaming.ArchiveLocalFileLoader
namespace Sekai.Streaming;

class ArchiveLocalFileLoader
{
    public ArchiveLocalFileLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool LoadFrames(Stream stream)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B33;
        CallIndirect(x9);
        CallIndirect(x9);
        if ((x0 & (1UL << 63)) != 0) goto B32;
        goto B7;

    B6:
        CallIndirect(x9);
        if ((x0 & (1UL << 63)) != 0) goto B26;

    B7:
        CallIndirect(x9);
        // cmp x0, x23
        if (ArmCondition.GE) goto B26;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Streaming.ReplayFrameDataCache.GetCache(/* … */);
        if (x0 == 0) goto B33;
        if (x0 == 0) goto B33;
        ReplayFrameData.Read(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        goto B6;

    B14:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B36:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        goto B22;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B33;
        CP.ExpandableCache<__Il2CppFullySharedGenericType>.RestoreCache(/* … */);
        goto B6;

    B26:
        goto B32;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Streaming.ReplayFrameDataCache.RestoreCache(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
    }

    public bool LoadFrames(string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.IO.File.Exists(/* … */);
        if (w0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        System.IO.File.OpenRead(/* … */);
        if (x0 == 0) goto B6;
        System.IO.Stream.CopyTo(/* … */);
        if (x21 != 0) goto B7;
        goto B14;

    B6:
        if (x21 == 0) goto B14;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);

    B14:
        if (x20 != 0) goto B31;
        // cmp w22, #5
        if (ArmCondition.EQ) goto B17;
        if (w22 != 0) goto B19;

    B17:
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        Streaming.ArchiveLocalFileLoader.LoadFrames(/* … */);
        // cmp w0, #0

    B19:
        if (x19 == 0) goto B27;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);

    B27:
        if (x0 != 0) goto B30;
        // cmp w22, #4

    B29:
        return Result();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:
        // cmp w21, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B7;
        goto B14;

    B37:
        UnresolvedCall();
        goto B42;
        goto B41;
        goto B41;
        goto B41;

    B41:

    B42:
        // cmp w21, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B20;
        goto B27;

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override IEnumerator LoadFramesAsync(string fileName)
    {
        // Generated implementations: 6, 308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private ArchiveHeader LoadHeader(string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        System.IO.File.Exists(/* … */);
        if (w0 == 0) goto B9;
        _ = System.Text.Encoding.UTF8;
        System.IO.File.ReadAllText(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override IEnumerator LoadHeaderAsync()
    {
        // Generated implementations: 6, 352 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public bool SetTargetName(string targetName)
    {
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        ReplayUtility.GetTargetDirectoryPath(/* … */);
        UnresolvedCall();
        TailCall(System.IO.Directory.Exists);
    }

    public override bool Setup()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        ReplayUtility.GetTargetDirectoryPath(/* … */);
        UnresolvedCall();
        TailCall(System.IO.Directory.Exists);
    }

    public bool UpdateTargetName()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        ReplayUtility.GetTargetDirectoryPath(/* … */);
        UnresolvedCall();
        TailCall(System.IO.Directory.Exists);
    }

    public override bool get_IsRemote()
    {
        return Result();
    }

    public string get_TargetName()
    {
        return Result();
    }

}
