// Sekai.Streaming.ArchiveAssetbundleFileLoader
namespace Sekai.Streaming;

class ArchiveAssetbundleFileLoader
{
    public ArchiveAssetbundleFileLoader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override IEnumerator LoadFinishPreDataAsync()
    {
        // Generated implementations: 6, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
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

    private bool LoadFrames(string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        UnresolvedCall();
        CallConstructor<System.IO.MemoryStream>(/* … */);
        if (x20 == 0) goto B23;
        _ = UnityEngine.TextAsset.bytes;
        _ = UnityEngine.TextAsset.bytes;
        if (x0 == 0) goto B25;
        if (x21 == 0) goto B25;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        Streaming.ArchiveAssetbundleFileLoader.LoadFrames(/* … */);
        if (x20 == 0) goto B20;

    B13:
        if (x9 == 0) goto B40;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B15;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B20:
        if (x19 != 0) goto B24;
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B13;
        goto B20;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override IEnumerator LoadFramesAsync(string fileName)
    {
        // Generated implementations: 6, 316 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.AssetBundle.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B14;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B7:
        if (x19 == 0) goto B11;
        _ = UnityEngine.TextAsset.text;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnityEngine.JsonUtility.FromJson<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B14;
        return Result();

    B11:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override IEnumerator LoadHeaderAsync()
    {
        // Generated implementations: 6, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public override IEnumerator LoadPreDataAsync(Action<bool> onFinish)
    {
        // Generated implementations: 7, 772 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        if (x8 == 0) goto B5;
        AssetBundleResource.Unload(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public override bool Setup()
    {
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    private void UnloadAssetBundleResource()
    {
        if (x8 == 0) goto B5;
        AssetBundleResource.Unload(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public string get_AssetbundleName()
    {
        return Result();
    }

    public override bool get_IsRemote()
    {
        return Result();
    }

    public void set_AssetbundleName(string value)
    {
        TailCall(Unresolved);
    }

}
