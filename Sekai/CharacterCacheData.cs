// Sekai.CharacterCacheData
namespace Sekai;

class CharacterCacheData
{
    public CharacterCacheData()
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (x8 == 0) goto B11;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.Dispose(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        CharacterCacheData.UnloadAnimation(/* … */);
        CharacterCacheData.UnloadTexture(/* … */);
        if (x8 != 0) goto B4;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void Init(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetAreaSDName(/* … */);
        UnresolvedCall();
        return;
    }

    public void Init(string id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetAreaSDName(/* … */);
        TailCall(Unresolved);
    }

    public void InitFullName(string abNameFull)
    {
        if (x1 == 0) goto B6;
        System.String.Split(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B7;
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public bool LoadBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B16;

    B9:
        if (w8 == 0) goto B15;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadBundleAsync(MonoBehaviour executor, Action onError)
    {
        // Generated implementations: 6, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool LoadResource()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B71;
        goto B6;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B71;

    B6:
        if (x0 == 0) goto B87;
        _ = AssetBundleLoader.AB;
        if (x0 == 0) goto B87;
        UnityEngine.AssetBundle.LoadAllAssets(/* … */);
        if (x21 == 0) goto B87;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w9 == 0) goto B92;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B92:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B17:
        if (x8 == 0) goto B87;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x8 == 0) goto B87;
        if (x21 == 0) goto B87;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w9 == 0) goto B96;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B44;

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B87;
        if (x19 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B89;

    B26:
        if (w8 == 0) goto B88;
        UnresolvedCall();
        if (x8 == 0) goto B87;
        if (x19 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B89;

    B30:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B88;
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        goto B42;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B35:
        if (w8 == 0) goto B14;

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:

    B42:
        CP.LogUtility.LogError(/* … */);
        goto B72;

    B96:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;

    B44:
        if (x8 == 0) goto B87;
        if (x9 == 0) goto B58;
        if (x9 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B87;
        if (x25 == 0) goto B87;
        // cmp w9, #1
        if (ArmCondition.LT) goto B58;

    B51:
        if (x23 == 0) goto B87;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B73;
        if (x0 == 0) goto B87;
        UnresolvedCall();
        // cmp x26, x8
        if (ArmCondition.LT) goto B51;
        if (x8 == 0) goto B87;

    B58:
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B87;
        if (x23 == 0) goto B87;
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;

    B64:
        if (x22 == 0) goto B87;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B83;
        if (x0 == 0) goto B87;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B64;
        goto B72;

    B71:

    B72:
        return Result();

    B73:
        UnresolvedCall();
        if (x0 == 0) goto B87;
        if (x19 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B89;

    B76:
        if (w8 == 0) goto B88;
        UnresolvedCall();
        if (x21 == 0) goto B79;
        UnresolvedCall();
        if (x0 == 0) goto B89;

    B79:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B88;
        UnresolvedCall();
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        goto B99;

    B83:
        UnresolvedCall();
        if (x0 == 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:

    B99:
        goto B42;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadResourceAsync(MonoBehaviour executor, Action onError)
    {
        // Generated implementations: 6, 3200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UnloadAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B4;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        UnresolvedCall();

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnloadBundle(bool unloadABResource = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.Dispose(/* … */);

    B6:
        TailCall(Unresolved);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UnloadTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        Spine.Atlas.Dispose(/* … */);

    B14:
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B4;

    B17:
        // cmp w25, w9
        if (ArmCondition.GE) goto B4;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Material.mainTexture;
        UnityEngine.Resources.UnloadAsset(/* … */);
        if (x8 != 0) goto B17;
        UnresolvedCall();
        goto B32;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B27;
        System.Array.Clear(/* … */);
        goto B27;

    B26:

    B27:
        UnresolvedCall();

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<TextAsset> get_AdditionalAnimationAssets()
    {
        return Result();
    }

    public SpineBuildData get_BuildData()
    {
        return Result();
    }

    public string get_BundleName()
    {
        return Result();
    }

    public string get_BundleNameBase()
    {
        return Result();
    }

    public SkeletonDataAsset get_SkeletonData()
    {
        return Result();
    }

    public List<SpineAtlasAsset> get_TextureAssets()
    {
        return Result();
    }

}
