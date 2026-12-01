// Sekai.Live2D.Live2DModelLoader
namespace Sekai.Live2D;

class Live2DModelLoader
{
    public Live2DModelLoader(string keyCode)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Destroy()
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
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B30;
        Live2D.Live2DManager.IsBundleInUse(/* … */);
        if (w0 != 0) goto B31;
        goto B3;

    B27:
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B9;

    B10:
        UnresolvedCall();

    B28:
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        UnresolvedCall();
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        goto B15;

    B30:
        UnresolvedCall();
        Live2D.Live2DManager.IsBundleInUse(/* … */);
        if (w0 == 0) goto B3;

    B31:
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        if (x23 == 0) goto B35;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B35:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CP.LogUtility.WriteLog(/* … */);

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        AssetManager.DisposeImmediate(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B15:
        if (x8 == 0) goto B22;
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;

    B19:
        if (x8 == 0) goto B22;
        Live2D.Live2DLoaderBase.Unload<object>(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B19;
        goto B21;

    B22:
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void LoadAssetBundle(AssetBundleLoader loader, Live2DBuildModelData buildData)
    {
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

    B78:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x21 == 0) goto B73;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B73;
        if (x25 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B9:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B14:
        if (x8 == 0) goto B73;
        if (x9 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B73;
        goto B20;

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        if (x8 == 0) goto B73;

    B20:
        if (x9 == 0) goto B73;
        // cmp x28, x10
        if (ArmCondition.GE) goto B39;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        System.IO.Path.GetFileName(/* … */);
        if (x26 == 0) goto B73;
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B73;
        // cmp x28, x8
        if (ArmCondition.HS) goto B74;
        UnresolvedCall();
        if (x8 == 0) goto B73;
        // cmp x28, x9
        if (ArmCondition.HS) goto B74;
        if (w9 == 0) goto B81;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;
        goto B33;

    B81:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B19;

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B73;
        if (x25 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B36:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B39:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x8 == 0) goto B73;
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        System.IO.Path.GetFileName(/* … */);
        if (x25 == 0) goto B73;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w8 == 0) goto B47;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B48;
        goto B55;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B55;

    B48:
        UnresolvedCall();
        if (x0 == 0) goto B73;
        if (x24 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B51:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);

    B55:
        if (x8 == 0) goto B73;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B72;
        if (x8 == 0) goto B73;
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        System.IO.Path.GetFileName(/* … */);
        if (x20 == 0) goto B73;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w9 == 0) goto B90;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B65;
        goto B72;

    B90:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B72;

    B65:
        UnresolvedCall();
        if (x0 == 0) goto B73;
        if (x22 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B75;

    B68:
        if (w8 == 0) goto B74;
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CP.LogUtility.LogError(/* … */);

    B72:
        return;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void LoadAssetBundle(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B32:
        if (w8 == 0) goto B38;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B5;
        goto B25;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B38:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;

    B5:
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B15;
        UnresolvedCall();
        CallIndirect(x8);
        UnresolvedCall();
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x19 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B11:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B22;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (x19 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B27;

    B18:
        if (w8 == 0) goto B26;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:

    B22:
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B24:
        TailCall(Sekai.Live2D.Live2DModelLoader.LoadAssetBundle);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadAssetBundleAsync(string assetBundleName)
    {
        // Generated implementations: 9, 3716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LoadResource(string resourcePath)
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
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.IO.Path.GetDirectoryName(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B84;
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B86;
        if (x25 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B89;

    B11:
        if (w8 == 0) goto B87;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        goto B71;

    B15:
        if (x8 == 0) goto B85;
        if (x9 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B73;
        goto B21;

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        if (x8 == 0) goto B73;

    B21:
        if (x9 == 0) goto B72;
        // cmp x19, x10
        if (ArmCondition.GE) goto B41;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.IO.Path.GetDirectoryName(/* … */);
        if (x8 == 0) goto B78;
        if (x8 == 0) goto B80;
        // cmp x19, x9
        if (ArmCondition.HS) goto B76;
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (x26 == 0) goto B74;
        // cmp x19, x8
        if (ArmCondition.HS) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B75;
        // cmp x19, x9
        if (ArmCondition.HS) goto B77;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B81;
        if (x25 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B83;

    B38:
        if (w8 == 0) goto B82;
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B41:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x8 == 0) goto B90;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B92;
        if (x24 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B96;

    B51:
        if (w8 == 0) goto B93;
        UnresolvedCall();
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);

    B55:
        if (x8 == 0) goto B88;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (x8 == 0) goto B91;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        System.IO.Path.GetFileNameWithoutExtension(/* … */);
        System.String.Concat(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        UnresolvedCall();
        if (x0 == 0) goto B94;
        if (x20 == 0) goto B66;
        UnresolvedCall();
        if (x0 == 0) goto B97;

    B66:
        if (w8 == 0) goto B95;
        UnresolvedCall();
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        CP.LogUtility.LogError(/* … */);

    B70:

    B71:
        return;

    B72:
        UnresolvedCall();
        goto B161;

    B73:
        UnresolvedCall();
        goto B161;

    B74:
        UnresolvedCall();
        goto B161;

    B75:
        UnresolvedCall();
        goto B161;

    B76:
        UnresolvedCall();
        goto B161;

    B77:
        UnresolvedCall();
        goto B161;

    B78:
        UnresolvedCall();
        goto B161;

    B79:
        UnresolvedCall();
        goto B161;

    B80:
        UnresolvedCall();
        goto B161;

    B81:
        UnresolvedCall();
        goto B161;

    B82:
        UnresolvedCall();
        goto B161;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        goto B161;

    B84:
        UnresolvedCall();
        goto B161;

    B85:
        UnresolvedCall();
        goto B161;

    B86:
        UnresolvedCall();
        goto B161;

    B87:
        UnresolvedCall();
        goto B161;

    B88:
        UnresolvedCall();
        goto B161;

    B89:
        UnresolvedCall();
        UnresolvedCall();
        goto B161;

    B90:
        UnresolvedCall();
        goto B161;

    B91:
        UnresolvedCall();
        goto B161;

    B92:
        UnresolvedCall();
        goto B161;

    B93:
        UnresolvedCall();
        goto B161;

    B94:
        UnresolvedCall();
        goto B161;

    B95:
        UnresolvedCall();
        goto B161;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        goto B161;

    B97:
        UnresolvedCall();
        UnresolvedCall();
        goto B161;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;
        goto B158;

    B158:
        // cmp w1, #1
        if (ArmCondition.NE) goto B160;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        TailCall(CP.LogUtility.LogException);

    B160:
        UnresolvedCall();

    B155:
        UnresolvedCall();
        UnresolvedCall();

    B161:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public IEnumerator LoadResourceAsync(string resourcePath)
    {
        // Generated implementations: 6, 2876 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Live2DBuildModelData get_BuildData()
    {
        return Result();
    }

    public TextAsset get_Moc3Asset()
    {
        return Result();
    }

    public TextAsset get_PhysicsAsset()
    {
        return Result();
    }

    public Texture2D[] get_Textures()
    {
        return Result();
    }

    public TextAsset get_UserDataAsset()
    {
        return Result();
    }

    private void set_BuildData(Live2DBuildModelData value)
    {
        TailCall(Unresolved);
    }

    private void set_Moc3Asset(TextAsset value)
    {
        TailCall(Unresolved);
    }

    private void set_PhysicsAsset(TextAsset value)
    {
        TailCall(Unresolved);
    }

    private void set_Textures(Texture2D[] value)
    {
        TailCall(Unresolved);
    }

    private void set_UserDataAsset(TextAsset value)
    {
        TailCall(Unresolved);
    }

}
