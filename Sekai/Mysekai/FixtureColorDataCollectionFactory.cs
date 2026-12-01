// Sekai.Mysekai.FixtureColorDataCollectionFactory
namespace Sekai.Mysekai;

class FixtureColorDataCollectionFactory
{
    public static FixtureColorDataCollection CreateByPath(string path)
    {
        return Result();
    }

    public static FixtureColorDataCollection CreateByResourceName(MasterMysekaiFixture fixtureMaster, AssetBundleLoader fixtureLoader, string resourceName, MasterMysekaiBlueprintTerm term)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x22 == 0) goto B6;
        System.String.Substring(/* … */);
        System.String.Concat(/* … */);
        Mysekai.FixtureColorDataCollectionFactory.GetMasterMysekaiFixtureToColors(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public static FixtureColorDataCollection CreateByResourceName(MasterMysekaiFixture fixtureMaster, string resourceName, MasterMysekaiBlueprintTerm term)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B18;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsWallAppearance(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsWallAppearance(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (w8 == 0) goto B13;
        Mysekai.MysekaiFixtureUtility.IsFloorAppearance(/* … */);
        if (w0 == 0) goto B14;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetMyRoomSkinAssetBundleName(/* … */);
        if (x22 != 0) goto B15;
        goto B18;

    B13:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsFloorAppearance(/* … */);
        if (w0 != 0) goto B9;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B18;

    B15:
        AssetManager.LoadAssetBundle(/* … */);
        Mysekai.FixtureColorDataCollectionFactory.CreateByResourceName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B18;
        if (x0 == 0) goto B18;
        AssetManager.DisposeImmediate(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public static List<FixtureColorData> GetMasterMysekaiFixtureToColors(MasterMysekaiFixture fixtureMaster, AssetBundleLoader fixtureLoader, string baseTextureName, MasterMysekaiBlueprintTerm term)
    {
        if ((w8 & (1UL << 0)) != 0) goto B87;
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

    B87:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B53;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.MysekaiFixtureUtility.LoadTexture(/* … */);
        Mysekai.MysekaiFixtureUtility.LoadAdditionalTextures(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B89:
        System.String.IsNullOrEmpty(/* … */);
        if (x24 != 0) goto B91;
        goto B92;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B89;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B13:
        if (w8 == 0) goto B56;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        CP.LogUtility.LogError(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (x24 == 0) goto B92;

    B91:
        MysekaiUserDataUtility.IsCreateCountLimit(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureColorData>(/* … */);
        if (x19 == 0) goto B61;
        UnresolvedCall();

    B92:
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B93;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B93;

    B28:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B58;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        Mysekai.MysekaiFixtureUtility.LoadTexture(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CP.LogUtility.LogError(/* … */);

    B94:
        System.String.IsNullOrEmpty(/* … */);
        if (x24 == 0) goto B23;
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        Mysekai.MysekaiFixtureUtility.LoadAdditionalTextures(/* … */);
        MysekaiUserDataUtility.IsCreateCountLimit(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureColorData>(/* … */);
        if (x19 == 0) goto B59;
        UnresolvedCall();
        goto B23;

    B97:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B53:
        return Result();

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;
        goto B98;

    B98:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
