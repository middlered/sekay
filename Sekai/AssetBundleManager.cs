// Sekai.AssetBundleManager
namespace Sekai;

class AssetBundleManager
{
    static AssetBundleManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public AssetBundleManager()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    private bool CheckAllReady(AssetBundleManager.ParallelDownloadContainer[] dlContainers, int myIndex)
    {
        if (x1 == 0) goto B9;
        // cmp w11, #1
        if (ArmCondition.LT) goto B8;
        goto B12;

    B11:
        // cmp x12, x11
        if (x13 == 0) goto B7;

    B12:
        if (x10 == 0) goto B11;
        if (x14 == 0) goto B9;
        if (w14 == 0) goto B11;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public bool CheckNeedsDownload(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B13;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B13:
        return Result();

    B14:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B51;
        if (w9 == 0) goto B31;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B38;
        goto B51;

    B31:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B38:
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B49;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.NE) goto B51;

    B49:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B52;
        AssetBundleMetaManager.UpdateClientMetaLastCheckDate(/* … */);

    B61:
        return Result();

    B51:
        return Result();

    B52:
        UnresolvedCall();
    }

    public void CleanUpMemory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public void CleanUpOldBundles()
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<CleanUpOldBundlesCore>d__125>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B7:
        UnresolvedCall();
    }

    private IEnumerator CleanUpOldBundlesCore()
    {
        // Generated implementations: 7, 2000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<CleanUpOldBundlesCore>d__125>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void CleanUpOldClientAssetBundleInfo()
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

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B82;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B83;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B160;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B160:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B87;
        UnresolvedCall();
        goto B6;

    B17:

    B18:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B84;
        if (x0 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B161;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B161:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B76;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B21;

    B30:

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B86;
        // cmp w20, #7
        if (ArmCondition.EQ) goto B34;
        if (w20 != 0) goto B72;

    B34:
        _ = UnityEngine.Time.realtimeSinceStartup;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();
        if (w0 == 0) goto B37;
        // cmp w2, #1
        if (ArmCondition.LT) goto B38;
        System.Array.Clear(/* … */);
        goto B38;

    B37:

    B38:
        if (x8 == 0) goto B88;
        if (x0 == 0) goto B89;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B90;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B42:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B162;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B162:
        if ((w9 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B77;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        goto B42;

    B52:

    B53:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B91;
        // cmp w20, #0xa
        if (ArmCondition.EQ) goto B56;
        if (w20 != 0) goto B72;

    B56:
        _ = UnityEngine.Time.realtimeSinceStartup;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B163;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B163:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B57;

    B66:

    B67:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B92;
        // cmp w21, #0xd
        if (ArmCondition.EQ) goto B70;
        if (w21 != 0) goto B72;

    B70:
        if ((w8 & (1UL << 0)) == 0) goto B72;
        AssetBundleManager.SaveClientAssetBundleInfoCore(/* … */);

    B72:
        return;

    B73:
        UnresolvedCall();
        goto B158;

    B74:
        UnresolvedCall();
        goto B158;

    B75:
        UnresolvedCall();
        goto B158;

    B76:
        UnresolvedCall();
        goto B158;

    B77:
        UnresolvedCall();
        goto B158;

    B78:
        UnresolvedCall();
        goto B158;

    B79:
        UnresolvedCall();
        goto B158;

    B80:
        UnresolvedCall();
        goto B158;

    B81:
        UnresolvedCall();
        goto B158;

    B82:
        UnresolvedCall();
        goto B158;

    B83:
        UnresolvedCall();
        goto B158;

    B84:
        UnresolvedCall();
        goto B158;

    B85:
        UnresolvedCall();
        goto B158;

    B86:
        UnresolvedCall();
        goto B158;

    B87:
        UnresolvedCall();
        goto B158;

    B88:
        UnresolvedCall();
        goto B158;

    B89:
        UnresolvedCall();
        goto B158;

    B90:
        UnresolvedCall();
        goto B158;

    B91:
        UnresolvedCall();
        goto B158;

    B92:
        UnresolvedCall();
        goto B158;
        goto B117;
        goto B117;
        goto B117;
        goto B139;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B105;

    B105:
        goto B148;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;
        goto B117;

    B117:
        goto B152;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B138;
        goto B138;
        goto B138;
        goto B138;

    B126:
        // cmp w21, #1
        if (ArmCondition.NE) goto B129;
        UnresolvedCall();
        UnresolvedCall();
        goto B67;

    B129:
        UnresolvedCall();
        goto B152;
        goto B143;
        goto B143;
        goto B143;
        goto B147;
        goto B147;
        goto B147;
        goto B143;
        goto B147;

    B138:

    B139:
        // cmp w21, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        goto B53;

    B142:
        UnresolvedCall();
        goto B152;

    B143:
        // cmp w21, #1
        if (ArmCondition.NE) goto B146;
        UnresolvedCall();
        UnresolvedCall();
        goto B31;

    B146:
        UnresolvedCall();
        goto B152;

    B147:

    B148:
        // cmp w21, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        goto B18;

    B151:
        UnresolvedCall();

    B152:
        // cmp w21, #1
        if (ArmCondition.NE) goto B159;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B156;
        UnresolvedCall();

    B156:
        CP.LogUtility.LogException(/* … */);
        goto B72;

    B157:
        UnresolvedCall();
        UnresolvedCall();

    B158:
        UnresolvedCall();

    B159:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ClearCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        AssetBundleManager.CreateCachePath(/* … */);
        if (x1 == 0) goto B8;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetBundleMetaManager.ClearCache(/* … */);
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        CP.FileUtility.DeleteDirectory(/* … */);

    B34:
        return;

    B14:
        UnresolvedCall();
        goto B29;

    B15:
        UnresolvedCall();
        goto B29;

    B16:
        UnresolvedCall();
        goto B29;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        TailCall(CP.LogUtility.LogException);

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ClearServerBundleInfo()
    {
        TailCall(Unresolved);
    }

    private bool CreateAssetBundleCacheDirectory(string directoryName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        System.String.Format(/* … */);
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        CP.FileUtility.CreateDirectory(/* … */);
        return Result();
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateCachePath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.persistentDataPath;
        UnresolvedCall();
        System.String.Concat(/* … */);
        TailCall(Unresolved);
    }

    private string CreateDownloadUrl(string bundleName, bool isRetry)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(System.IO.Path.Combine);

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (w8 != 0) goto B21;
        goto B14;

    B19:
        if (w9 != 0) goto B22;

    B14:
        UnresolvedCall();

    B21:

    B22:
        System.IO.Path.Combine(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public void DeleteAssetBundles(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B46:
        AssetBundleManager.FindAssetBundles(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleManager.DeleteBundle(/* … */);
        goto B4;

    B11:

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B19;

    B13:
        AssetBundleManager.SaveClientAssetBundleInfoCore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetBundleMetaManager.SaveClientAssetBundleMetaMapCore(/* … */);
        if (x0 != 0) goto B18;
        return;

    B16:
        UnresolvedCall();
        goto B36;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B36;
        goto B30;
        goto B30;
        goto B29;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        goto B12;

    B27:

    B28:
        UnresolvedCall();

    B29:

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CP.LogUtility.LogException(/* … */);
        goto B13;

    B35:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        goto B40;
        goto B28;
        goto B40;
        UnresolvedCall();

    B40:
        // cmp w1, w8
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool DeleteBundle(string bundleName, bool isSaveClientAssetBundleInfo = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        AssetBundleManager.ExistsDownloadedBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        AssetBundleManager.GetStorageAssetBundleName(/* … */);
        CP.FileUtility.DeleteFile(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        AssetBundleMetaManager.RemoveClientMetaLastCheckDate(/* … */);
        goto B13;

    B9:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        AssetBundleMetaManager.RemoveClientMetaLastCheckDate(/* … */);

    B13:
        if ((w20 & (1UL << 0)) == 0) goto B68;
        AssetBundleManager.SaveClientAssetBundleInfoCore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleMetaManager.SaveClientAssetBundleMetaMapCore(/* … */);

    B68:
        return Result();

    B17:
        UnresolvedCall();
        goto B63;

    B18:
        UnresolvedCall();
        goto B63;

    B19:
        UnresolvedCall();
        goto B63;

    B20:
        UnresolvedCall();
        goto B63;

    B21:
        UnresolvedCall();
        goto B63;

    B22:
        UnresolvedCall();
        goto B63;

    B23:
        UnresolvedCall();
        goto B63;

    B24:
        UnresolvedCall();
        goto B63;

    B25:
        UnresolvedCall();
        goto B63;
        goto B57;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B58;
        goto B64;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B62:
        UnresolvedCall();
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator DownloadOne(UnityWebRequestClient www, string bundleName, AssetBundleManager.DownloadEventHandler onError, bool isRetry = false)
    {
        // Generated implementations: 6, 3048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<DownloadOne>d__106>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void DownloadResourceList(AssetBundleManager.DownloadResourceResultHandler onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = EnvironmentConfig.AssetBundleDataVersion;
        AssetBundleManager.DownloadResourceListProduction(/* … */);
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator DownloadResourceListProduction(string version, Action<UnityWebRequestClient> onFinished, bool saveAssetBundleInfo = true)
    {
        // Generated implementations: 6, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<DownloadResourceListProduction>d__85>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool ExistsBundleFile(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool ExistsClientBundleFile(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool ExistsDependencies(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        UnresolvedCall();
        goto B27;

    B14:
        UnresolvedCall();
        goto B27;

    B15:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool ExistsDownloadedBundleFile(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        AssetBundleManager.GetStorageAssetBundleName(/* … */);
        TailCall(System.IO.File.Exists);

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (w8 == 0) goto B26;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B22:
        if (w8 == 0) goto B28;

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B28:
        UnresolvedCall();
        goto B23;
    }

    private bool ExistsHugeDL(AssetBundleManager.ParallelDownloadContainer[] dlContainers, int myIndex)
    {
        if (x1 == 0) goto B9;
        // cmp w10, #1
        if (ArmCondition.LT) goto B8;
        goto B12;

    B11:
        // cmp x11, x10
        if (x13 == 0) goto B7;

    B12:
        if (x9 == 0) goto B11;
        if (x14 == 0) goto B9;
        // cmp w14, #2
        if (ArmCondition.NE) goto B11;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private List<string> FindAssetBundles(string assetBundleName)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.String.StartsWith(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B28;
        UnresolvedCall();
        goto B5;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return Result();

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetAssetBundleContainsNameFiles(string[] containNames)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B54;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B59;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B56;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 != 0) goto B21;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B37;

    B15:

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B55;
        // cmp w22, #3
        if (ArmCondition.EQ) goto B5;
        if (w22 == 0) goto B5;
        goto B52;

    B20:
        if (ArmCondition.GE) goto B35;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (x22 == 0) goto B20;
        if (ArmCondition.LT) goto B21;

    B30:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        // cmp x24, x8
        if (ArmCondition.LT) goto B30;
        goto B21;

    B33:
        if (x19 == 0) goto B36;
        UnresolvedCall();
        goto B21;

    B35:
        UnresolvedCall();
        goto B58;

    B36:
        UnresolvedCall();
        goto B58;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        goto B58;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        goto B16;

    B52:

    B53:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B60;

    B54:
        return Result();

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B66;
        goto B70;
        goto B65;
        goto B70;
        goto B70;
        goto B70;

    B65:

    B66:
        goto B71;
        goto B70;

    B70:

    B71:
        // cmp w20, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        goto B53;

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetAssetBundleContainsNameFilesInCategory(string categoryName, string[] containNames)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B24;
        goto B9;

    B8:
        // cmp w8, #0
        if (ArmCondition.GT) goto B28;

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B18:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        // cmp x26, x8
        if (ArmCondition.LT) goto B18;
        goto B9;

    B21:
        if (x19 == 0) goto B29;
        UnresolvedCall();
        goto B9;

    B23:
        goto B26;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B32;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B31;

    B27:
        return Result();

    B28:
        UnresolvedCall();
        goto B37;

    B29:
        UnresolvedCall();
        goto B37;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();

    B37:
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
        goto B26;

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetAssetBundleContainsNameFilesInCategory(string categoryName, string[] containNames, string[] excludeNames)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B30;
        if (x0 == 0) goto B48;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B28;
        if (x21 == 0) goto B78;
        goto B10;

    B9:
        // cmp w8, #0
        if (ArmCondition.GT) goto B47;

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B76;

    B75:
        // cmp x28, x8
        if (ArmCondition.GE) goto B10;

    B76:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;

    B23:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        // cmp x26, x8
        if (ArmCondition.LT) goto B23;
        goto B75;

    B26:
        if (x19 == 0) goto B46;
        UnresolvedCall();
        goto B75;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B50;

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B49;

    B30:
        return Result();

    B78:
        goto B33;

    B32:
        // cmp w8, #0
        if (ArmCondition.GT) goto B47;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B42:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        // cmp x25, x8
        if (ArmCondition.LT) goto B42;
        goto B33;

    B45:
        UnresolvedCall();
        goto B55;

    B46:
        UnresolvedCall();
        goto B55;

    B47:
        UnresolvedCall();
        goto B55;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();

    B55:
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetAssetBundleHeader(FileStream stream)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CallIndirect(x9);
        TailCall(System.BitConverter.ToInt32);

    B6:
        UnresolvedCall();
    }

    public long GetClientBundleFileSize(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public long GetClientBundleFileTotalSize()
    {
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B7;
        if (x20 != 0) goto B11;
        goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);
    }

    public List<string> GetClientBundleNameList()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<>c__DisplayClass95_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public string[] GetDependencies(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private List<string> GetRemoveUnnecessaryAssetBundles(Dictionary<string, AssetBundleElement> bundles)
    {
        // Generated implementations: 2, 380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B35;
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

    B35:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<>c__DisplayClass84_0>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.TextAsset.text;
        UnresolvedCall();
        CallConstructor<System.IO.StringReader>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (x21 == 0) goto B32;
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) != 0) goto B30;
        goto B9;

    B7:

    B8:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) != 0) goto B30;

    B9:
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        System.String.Split(/* … */);
        if (x0 == 0) goto B32;
        if (w8 == 0) goto B33;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B18:
        if (w8 == 0) goto B33;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B33;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        goto B8;

    B27:
        if (w8 == 0) goto B33;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) == 0) goto B9;

    B30:
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetServerAssetBundleMatchList(string regularExpressionName)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B21;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x19 == 0) goto B22;
        UnresolvedCall();
        goto B6;

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B20;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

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
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetServerInfoAssetBundleName(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B10;
        System.String.Format(/* … */);
        return Result();

    B10:
        System.String.Format(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private string GetStorageAssetBundleName(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = UnityEngine.Application.streamingAssetsPath;
        System.String.Concat(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B9;

    B11:
        System.String.Format(/* … */);
        return Result();

    B19:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;

    B9:
        System.String.Format(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    private string GetStreamingAssetsAssetBundleName(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Application.streamingAssetsPath;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B9;
        System.String.Format(/* … */);
        return Result();

    B9:
        System.String.Format(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public int InitBundleListDownloadInfo(List<string> bundleNames, Action onAssetBundleError)
    {
        if ((w8 & (1UL << 0)) != 0) goto B191;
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

    B191:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadInfo>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B79;
        if (x9 == 0) goto B79;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B148;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B148:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B72;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B92;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x21 == 0) goto B91;
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B89;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B94;

    B32:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B81;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B84;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B87;
        if (x0 == 0) goto B86;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B88;
        if (x8 == 0) goto B85;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B97;
        if (x0 == 0) goto B98;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B96;
        if (x28 == 0) goto B95;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B49;

    B47:

    B48:
        // cmp x25, x8
        if (ArmCondition.GE) goto B12;

    B49:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x27 == 0) goto B76;
        if (x8 == 0) goto B73;
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B47;
        goto B78;

    B60:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Debug.LogError(/* … */);
        CP.SystemUtility.SafeCallback(/* … */);
        goto B12;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        if (x21 == 0) goto B79;
        if (x0 == 0) goto B79;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        AssetBundleManager.SaveClientAssetBundleInfoCore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        AssetBundleMetaManager.SaveClientAssetBundleMetaMapCore(/* … */);
        if (x8 == 0) goto B79;
        return Result();

    B69:
        UnresolvedCall();
        goto B150;

    B70:
        UnresolvedCall();
        goto B150;

    B71:
        UnresolvedCall();
        goto B150;

    B72:
        UnresolvedCall();
        goto B150;

    B73:
        UnresolvedCall();
        goto B150;

    B74:
        UnresolvedCall();
        goto B150;

    B75:
        UnresolvedCall();
        goto B150;

    B76:
        UnresolvedCall();
        goto B150;

    B77:
        UnresolvedCall();
        goto B150;

    B78:
        UnresolvedCall();
        goto B150;

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        goto B150;

    B81:
        UnresolvedCall();
        goto B150;

    B82:
        UnresolvedCall();
        goto B150;

    B83:
        UnresolvedCall();
        goto B150;

    B84:
        UnresolvedCall();
        goto B150;

    B85:
        UnresolvedCall();
        goto B150;

    B86:
        UnresolvedCall();
        goto B150;

    B87:
        UnresolvedCall();
        goto B150;

    B88:
        UnresolvedCall();
        goto B150;

    B89:
        UnresolvedCall();
        goto B150;

    B90:
        UnresolvedCall();
        goto B150;

    B91:
        UnresolvedCall();
        goto B150;

    B92:
        UnresolvedCall();
        goto B150;

    B93:
        UnresolvedCall();
        goto B150;

    B94:
        UnresolvedCall();
        goto B150;

    B95:
        UnresolvedCall();
        goto B150;

    B96:
        UnresolvedCall();
        goto B150;

    B97:
        UnresolvedCall();
        goto B150;

    B98:
        UnresolvedCall();

    B150:
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;

    B144:
        // cmp w1, #1
        if (ArmCondition.NE) goto B190;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B64;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int InitCategoryDownloadInfo(List<string> categoryNames, List<string> bundleNames)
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

    B2:
        if (x8 == 0) goto B143;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadInfo>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B214;
        if (x9 == 0) goto B214;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B214;
        if (x0 == 0) goto B214;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B315;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B14;

    B13:
        UnityEngine.Debug.LogWarning(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B144;
        if ((w9 & (1UL << 0)) != 0) goto B307;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B307:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B210;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if (x0 == 0) goto B211;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B212;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if ((w9 & (1UL << 0)) != 0) goto B308;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B308:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x8 == 0) goto B86;
        if (x0 == 0) goto B87;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;
        if (x8 == 0) goto B92;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x22 == 0) goto B95;
        if (x8 == 0) goto B97;
        if (x0 == 0) goto B94;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B96;

    B42:
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B85;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B83;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B89;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B88;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B98;
        if (x0 == 0) goto B101;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B99;
        if (x22 == 0) goto B100;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B58;

    B309:

    B57:
        // cmp x28, x8
        if (ArmCondition.GE) goto B25;

    B58:
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B78;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x26 == 0) goto B79;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B309;
        UnresolvedCall();
        goto B242;

    B69:

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B213;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B14;
        if (w23 != 0) goto B145;

    B73:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();
        goto B13;

    B76:
        UnresolvedCall();
        goto B242;

    B77:
        UnresolvedCall();
        goto B242;

    B78:
        UnresolvedCall();
        goto B242;

    B79:
        UnresolvedCall();
        goto B242;

    B80:
        UnresolvedCall();
        goto B242;

    B81:
        UnresolvedCall();
        goto B242;

    B82:
        UnresolvedCall();
        goto B242;

    B83:
        UnresolvedCall();
        goto B242;

    B84:
        UnresolvedCall();
        goto B242;

    B85:
        UnresolvedCall();
        goto B242;

    B86:
        UnresolvedCall();
        goto B242;

    B87:
        UnresolvedCall();
        goto B242;

    B88:
        UnresolvedCall();
        goto B242;

    B89:
        UnresolvedCall();
        goto B242;

    B90:
        UnresolvedCall();
        goto B242;

    B91:
        UnresolvedCall();
        goto B242;

    B92:
        UnresolvedCall();
        goto B242;

    B93:
        UnresolvedCall();
        goto B242;

    B94:
        UnresolvedCall();
        goto B242;

    B95:
        UnresolvedCall();
        goto B242;

    B96:
        UnresolvedCall();
        goto B242;

    B97:
        UnresolvedCall();
        goto B242;

    B98:
        UnresolvedCall();
        goto B242;

    B99:
        UnresolvedCall();
        goto B242;

    B100:
        UnresolvedCall();
        goto B242;

    B101:
        UnresolvedCall();
        goto B242;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;
        goto B141;

    B141:
        // cmp w23, #1
        if (ArmCondition.NE) goto B243;
        UnresolvedCall();
        UnresolvedCall();
        goto B70;

    B143:
        goto B207;

    B144:

    B145:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B304;

    B146:
        // cmp w8, #4
        if (ArmCondition.NE) goto B207;

    B315:
        if (x21 == 0) goto B202;
        // cmp w8, #1
        if (ArmCondition.LT) goto B202;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B151;

    B150:
        UnityEngine.Debug.LogError(/* … */);

    B151:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B201;
        if ((w9 & (1UL << 0)) != 0) goto B312;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B156;
        goto B157;

    B312:
        if ((w9 & (1UL << 0)) != 0) goto B157;

    B156:
        UnresolvedCall();

    B157:
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B151;
        if (x8 == 0) goto B215;
        if (x0 == 0) goto B216;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B199;
        if (x8 == 0) goto B223;
        if (x0 == 0) goto B224;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B171;
        if (x8 == 0) goto B232;
        if (x0 == 0) goto B233;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x24 == 0) goto B234;
        if (x8 == 0) goto B235;
        if (x0 == 0) goto B236;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B237;

    B171:
        if (x8 == 0) goto B225;
        if (x0 == 0) goto B226;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B227;
        if (x8 == 0) goto B151;
        if (x8 == 0) goto B228;
        if (x0 == 0) goto B229;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B230;
        if (x8 == 0) goto B231;
        if (x8 == 0) goto B151;
        if (x8 == 0) goto B238;
        if (x0 == 0) goto B239;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B240;
        if (x24 == 0) goto B241;
        // cmp w8, #1
        if (ArmCondition.LT) goto B151;
        goto B188;

    B186:

    B187:
        // cmp x27, x8
        if (ArmCondition.GE) goto B151;

    B188:
        if (x8 == 0) goto B208;
        if (x0 == 0) goto B209;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B187;
        AssetBundleManager.CheckNeedsDownload(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B187;
        if (x8 == 0) goto B217;
        if (x0 == 0) goto B218;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x23 == 0) goto B219;
        if (x8 == 0) goto B220;
        if (x0 == 0) goto B221;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B186;
        goto B222;

    B199:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B150;
        UnresolvedCall();
        goto B150;

    B201:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B202:
        if (x21 == 0) goto B214;
        if (x0 == 0) goto B214;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        AssetBundleManager.SaveClientAssetBundleInfoCore(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B214;
        AssetBundleMetaManager.SaveClientAssetBundleMetaMapCore(/* … */);
        if (x8 == 0) goto B214;
        goto B207;

    B207:
        return Result();

    B208:
        UnresolvedCall();
        goto B242;

    B209:
        UnresolvedCall();
        goto B242;

    B210:
        UnresolvedCall();
        goto B242;

    B211:
        UnresolvedCall();
        goto B242;

    B212:
        UnresolvedCall();
        goto B242;

    B213:
        UnresolvedCall();
        goto B242;

    B214:
        UnresolvedCall();

    B215:
        UnresolvedCall();
        goto B242;

    B216:
        UnresolvedCall();
        goto B242;

    B217:
        UnresolvedCall();
        goto B242;

    B218:
        UnresolvedCall();
        goto B242;

    B219:
        UnresolvedCall();
        goto B242;

    B220:
        UnresolvedCall();
        goto B242;

    B221:
        UnresolvedCall();
        goto B242;

    B222:
        UnresolvedCall();
        goto B242;

    B223:
        UnresolvedCall();
        goto B242;

    B224:
        UnresolvedCall();
        goto B242;

    B225:
        UnresolvedCall();
        goto B242;

    B226:
        UnresolvedCall();
        goto B242;

    B227:
        UnresolvedCall();
        goto B242;

    B228:
        UnresolvedCall();
        goto B242;

    B229:
        UnresolvedCall();
        goto B242;

    B230:
        UnresolvedCall();
        goto B242;

    B231:
        UnresolvedCall();
        goto B242;

    B232:
        UnresolvedCall();
        goto B242;

    B233:
        UnresolvedCall();
        goto B242;

    B234:
        UnresolvedCall();
        goto B242;

    B235:
        UnresolvedCall();
        goto B242;

    B236:
        UnresolvedCall();
        goto B242;

    B237:
        UnresolvedCall();
        goto B242;

    B238:
        UnresolvedCall();
        goto B242;

    B239:
        UnresolvedCall();
        goto B242;

    B240:
        UnresolvedCall();
        goto B242;

    B241:
        UnresolvedCall();

    B242:

    B243:
        UnresolvedCall();
        goto B302;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B296;
        goto B301;
        goto B301;
        goto B301;
        goto B301;
        goto B301;
        goto B301;
        goto B296;
        goto B296;
        goto B296;
        goto B301;
        goto B301;
        goto B301;
        goto B296;
        goto B296;
        goto B296;

    B296:
        // cmp w1, #1
        if (ArmCondition.NE) goto B299;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B202;
        UnresolvedCall();

    B299:
        UnresolvedCall();
        goto B306;
        goto B301;

    B301:

    B302:
        // cmp w23, #1
        if (ArmCondition.NE) goto B305;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B146;

    B304:
        UnresolvedCall();

    B305:
        UnresolvedCall();

    B306:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitLocalPaths()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AssetBundleManager.CreateCachePath(/* … */);
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        CP.FileUtility.CreateDirectory(/* … */);

    B4:
        UnityEngine.iOS.Device.SetNoBackupFlag(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.IO.Path.Combine(/* … */);
        TailCall(Unresolved);
    }

    private bool InitPaths()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        AssetBundleManager.InitLocalPaths(/* … */);
        if (w8 == 0) goto B10;

    B2:
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B11;

    B3:
        if (x22 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = EnvironmentConfig.AssetBundleUrlBase;
        _ = EnvironmentConfig.AssetBundleDataVersion;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        _ = EnvironmentConfig.AssetBundleSecondaryUrlBase;
        _ = EnvironmentConfig.AssetBundleDataVersion;
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        _ = EnvironmentConfig.AssetHash;
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        _ = EnvironmentConfig.AssetHash;
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        goto B20;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleManager.InitLocalPaths(/* … */);
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        if (x0 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        // cmp x22, #0
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;
    }

    public bool Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AssetBundleManager.InitPaths(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B8;
        _ = ClientConfig.AssetBundle.AssetBundleCompareType;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B6:
        System.String.op_Equality(/* … */);

    B7:

    B8:
        _ = ClientConfig.AssetBundle.IsSecondaryDownload;
        AssetBundleManager.LoadClientAssetBundleInfo(/* … */);

    B9:
        return Result();
    }

    public void InitializeForLocalCache()
    {
        AssetBundleManager.InitLocalPaths(/* … */);
        TailCall(Sekai.AssetBundleManager.LoadClientAssetBundleInfo);
    }

    public IEnumerator IsRequireBundleListDownloadInfo(string[] bundleNames, float delay, int intervalCount, Action<bool> callback)
    {
        // Generated implementations: 6, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<IsRequireBundleListDownloadInfo>d__90>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public AssetBundleResource LoadAssetBundle(string bundleName, uint readBufferSize = 65536)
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

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        AssetBundleManager.GetStorageAssetBundleName(/* … */);
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        AssetBundleMetaManager.UpdateClientMetaLastCheckDate(/* … */);
        if (x21 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B34;
        UnityEngine.AssetBundle.LoadFromFile(/* … */);
        goto B67;

    B11:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        goto B52;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B25:
        if (w8 == 0) goto B56;

    B26:
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B27:
        if (w8 == 0) goto B58;

    B28:
        CP.LogUtility.LogError(/* … */);
        goto B52;

    B34:
        UnresolvedCall();
        CallConstructor<System.IO.FileStream>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleStream>(/* … */);
        UnityEngine.AssetBundle.LoadFromStream(/* … */);

    B67:
        UnresolvedCall();
        CallConstructor<AssetBundleResource>(/* … */);
        if (x22 == 0) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B73;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B74;

    B39:
        if (x8 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B60;

    B41:
        if (w8 == 0) goto B61;

    B42:
        if ((w8 & (1UL << 0)) == 0) goto B62;

    B43:
        if (w8 == 0) goto B75;

    B69:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B71;
        AssetBundleManager.DeleteBundle(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B76;
        if ((w8 & (1UL << 0)) == 0) goto B77;

    B47:
        if (w8 == 0) goto B78;

    B48:
        if ((w8 & (1UL << 0)) == 0) goto B79;

    B49:
        if (w8 == 0) goto B80;

    B70:
        CP.LogUtility.LogError(/* … */);

    B71:
        AssetBundleResource.Unload(/* … */);

    B52:

    B72:
        return Result();

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B58:
        UnresolvedCall();
        goto B28;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B39;

    B74:
        goto B72;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B60:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B69;

    B75:
        UnresolvedCall();
        goto B69;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B77:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B79:
        UnresolvedCall();
        if (w8 != 0) goto B70;

    B80:
        UnresolvedCall();
        goto B70;

    B64:
        UnresolvedCall();
    }

    public IEnumerator LoadAssetBundleAsync(string bundleName, Action<AssetBundleResource> onFinished, uint readBufferSize = 65536)
    {
        AssetBundleManager.LoadAssetBundleAsyncCore(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return Result();
    }

    public IEnumerator LoadAssetBundleAsyncCore(string bundleName, Action<AssetBundleResource> onFinished, uint readBufferSize = 65536)
    {
        // Generated implementations: 6, 1908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<LoadAssetBundleAsyncCore>d__110>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void LoadClientAssetBundleInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.IO.File.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        CP.FileUtility.ReadAllBytes(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<AssetBundleInfo>(/* … */);
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetBundleMetaManager.SetAssetBundleMeta(/* … */);
        return;

    B7:
        UnresolvedCall();
        goto B18;
        goto B12;
        goto B12;
        goto B12;
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AssetBundleInfo>(/* … */);
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool MatchWithServerInfo(AssetBundleElement elem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B44;
        if (x19 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B42;
        if (w8 == 0) goto B24;

    B7:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B45;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        goto B41;

    B24:
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B48;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B41:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B42:
        return Result();

    B43:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        return Result();

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B61;
        goto B61;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        goto B65;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B44;
        UnresolvedCall();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool MatchWithServerInfo(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B21;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B19:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B31;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B32;

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDownloadProgress(UnityWebRequestClient www)
    {
        if (x8 == 0) goto B9;
        if (x1 == 0) goto B10;
        _ = CP.UnityWebRequestClient.Progress;
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        _ = CP.UnityWebRequestClient.Progress;
        if (x1 == 0) goto B10;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B7;

    B7:
        if (x8 == 0) goto B10;
        TailJumpIndirect(x3);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDownloadProgress(UnityWebRequestClient www, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B13;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B10;
        // cmp w8, w9
        if (ArmCondition.HI) goto B10;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.GC.Collect(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;

    B10:
        if (x8 == 0) goto B13;
        TailJumpIndirect(x3);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnFinishGetAssetBundleInfoAPI(APICore<EmptyRequest, AssetBundleInfo> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        AssetBundleManager.ParseServerAssetBundleInfo(/* … */);
        if (x8 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B7:
        if (x9 == 0) goto B10;
        CallIndirect(x9);

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    protected override void OnInitialize()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void OverwriteDataVersion(string dataVersion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = EnvironmentConfig.AssetBundleUrlBase;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        _ = EnvironmentConfig.AssetBundleSecondaryUrlBase;
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        _ = EnvironmentConfig.AssetHash;
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        _ = EnvironmentConfig.AssetHash;
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        System.IO.Path.Combine(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator ParallelDownload(AssetBundleManager.ParallelDownloadContainer[] dlContainers, int myIndex, AssetBundleManager.DownloadEventHandler onError)
    {
        // Generated implementations: 7, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<ParallelDownload>d__100>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void ParseServerAssetBundleInfo()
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

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B17:
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        goto B6;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B6;

    B25:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B35;

    B28:
        UnresolvedCall();
        goto B35;

    B29:
        UnresolvedCall();
        goto B35;

    B30:
        UnresolvedCall();
        goto B35;

    B31:
        UnresolvedCall();
        goto B35;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator PollingUpdateClientInfo()
    {
        // Generated implementations: 6, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<PollingUpdateClientInfo>d__103>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public IEnumerator RemoveUnnecessaryAssetBundles(string version)
    {
        // Generated implementations: 7, 1556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<RemoveUnnecessaryAssetBundles>d__83>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void ReplaceEventHandler(AssetBundleManager.DownloadEventHandler onFinished, AssetBundleManager.DownloadEventHandler onError)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void SaveClientAssetBundleInfoCore(bool isForce)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B9;
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B6;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        goto B7;

    B6:
        UnresolvedCall();

    B7:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.FileUtility.WriteBytes(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        goto B23;

    B11:
        UnresolvedCall();
        goto B23;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogException(/* … */);
        return;

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAssetBundleHeader(FileStream stream, int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.BitConverter.GetBytes(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        TailJumpIndirect(x5);

    B6:
        UnresolvedCall();
    }

    public int StartBundleListDownload(List<string> bundleNames, AssetBundleManager.DownloadEventHandler onDownloadProgress, AssetBundleManager.DownloadEventHandler onFinished, AssetBundleManager.DownloadEventHandler onError, int parallelDLSize = 1)
    {
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        if (w0 == 0) goto B6;
        if ((w0 & (1UL << 31)) != 0) goto B9;
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        AssetBundleManager.StartDownload(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B6:
        if (x1 == 0) goto B12;
        if (x19 != 0) goto B11;
        goto B12;

    B9:
        if (x1 == 0) goto B12;
        if (x19 == 0) goto B12;

    B11:
        CallIndirect(x8);
        return Result();

    B12:
        UnresolvedCall();
    }

    public int StartCategoryDownload(List<string> categoryNames, List<string> bundleNames, AssetBundleManager.DownloadEventHandler onDownloadProgress, AssetBundleManager.DownloadEventHandler onFinished, AssetBundleManager.DownloadEventHandler onError, int parallelDLSize = 1)
    {
        AssetBundleManager.InitCategoryDownloadInfo(/* … */);
        if (w0 == 0) goto B6;
        if ((w0 & (1UL << 31)) != 0) goto B8;
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        AssetBundleManager.StartDownload(/* … */);
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        if (x8 == 0) goto B11;
        return Result();

    B6:
        if (x8 == 0) goto B11;
        return Result();

    B8:
        if (x1 == 0) goto B11;
        if (x20 == 0) goto B11;
        CallIndirect(x8);
        return Result();

    B11:
        UnresolvedCall();
    }

    private IEnumerator StartDownload(AssetBundleManager.DownloadEventHandler onProgress, AssetBundleManager.DownloadEventHandler onFinished, AssetBundleManager.DownloadEventHandler onError)
    {
        // Generated implementations: 7, 2656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<AssetBundleManager.<StartDownload>d__99>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void StopDownloadCoroutine()
    {
        CP.SystemUtility.StopCoroutine(/* … */);
        TailCall(CP.SystemUtility.StopCoroutine);
    }

    public static void XORStream(AssetBundleElement element, FileStream stream)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CallIndirect(x9);
        CP.SystemUtility.InvertedBytesAB(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x5);

    B6:
        UnresolvedCall();
    }

    public static void XORStream(FileStream stream, int headerValue)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.BitConverter.GetBytes(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CP.SystemUtility.InvertedBytesAB(/* … */);
        CallIndirect(x9);
        TailJumpIndirect(x5);

    B6:
        UnresolvedCall();
    }

    private AssetBundleManager.CompareType get_AssetCompareType()
    {
        return Result();
    }

    public bool get_IsCleanUpPause()
    {
        return Result();
    }

    public bool get_IsDownloading()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsValid()
    {
        // cmp x8, #0
        return Result();
    }

    public long get_TotalDownloadFileSize()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void set_AssetCompareType(AssetBundleManager.CompareType value)
    {
        return;
    }

    public void set_IsCleanUpPause(bool value)
    {
        return;
    }

}
