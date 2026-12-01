// Sekai.AssetBundleMetaManager
namespace Sekai;

class AssetBundleMetaManager
{
    public AssetBundleMetaManager()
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void ClearCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        CP.FileUtility.DeleteDirectory(/* … */);

    B6:
        UnresolvedCall();
        return;
        goto B9;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogException);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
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
        System.String.Concat(/* … */);
        TailCall(Unresolved);
    }

    private void InitLocalPaths()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.persistentDataPath;
        System.String.Concat(/* … */);
        UnresolvedCall();
        System.IO.Directory.Exists(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        CP.FileUtility.CreateDirectory(/* … */);

    B6:
        TailCall(UnityEngine.iOS.Device.SetNoBackupFlag);
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B36;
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

    B36:
        AssetBundleMetaManager.InitLocalPaths(/* … */);
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.IO.Path.Combine(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.TextAsset.text;
        UnresolvedCall();
        CallConstructor<System.IO.StringReader>(/* … */);
        if (x20 == 0) goto B33;
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) != 0) goto B32;
        goto B11;

    B9:

    B10:
        CP.LogUtility.LogError(/* … */);
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) != 0) goto B32;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B33;
        System.String.Split(/* … */);
        if (x0 == 0) goto B33;
        if (w8 == 0) goto B34;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B20:
        if (w8 == 0) goto B34;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B10;

    B29:
        if (w8 == 0) goto B34;
        if (x0 == 0) goto B33;
        UnresolvedCall();
        CallIndirect(x9);
        if ((w0 & (1UL << 31)) == 0) goto B11;

    B32:
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveClientMetaLastCheckDate(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SaveClientAssetBundleMetaMapCore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CP.FileUtility.WriteAllBytes(/* … */);
        return;
        goto B4;

    B4:
        // cmp w1, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(CP.LogUtility.LogException);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAssetBundleMeta()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.IO.File.Exists(/* … */);
        if (w0 == 0) goto B4;
        CP.FileUtility.ReadAllBytes(/* … */);
        CP.BinarySerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
        CallConstructor<AssetBundleClientMetaInfo>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void StartUpdateAllClientMeta(List<string> info, Action onFinish)
    {
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    private IEnumerator UpdateAllClientMeta(List<string> info)
    {
        // Generated implementations: 8, 1860 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateClientMetaLastCheckDate(string assetBundleName)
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

    B2:
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B21;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = System.DateTime.Ticks;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;

    B21:
        return;

    B22:
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<AssetBundleClientMetaElement>(/* … */);
        if (x22 == 0) goto B29;
        if (x20 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B39:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

}
