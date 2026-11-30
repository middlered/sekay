// Sekai.MusicVocalAssetCacheInfoUpdater
namespace Sekai;

class MusicVocalAssetCacheInfoUpdater
{
    public MusicVocalAssetCacheInfoUpdater()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicCacheSettingDataModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = MusicCacheSettingDataModel.Exists;
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B8;
        _ = MusicCacheSettingDataModel.CachedMusicIds;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void AddCacheTargetMusicVocalId(BootDataBase bootData)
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
        if (x19 == 0) goto B17;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B33;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B36;

    B7:
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B76;
        CallIndirect(x9);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B10:
        if (w8 == 0) goto B27;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.WriteLog(/* … */);

    B16:
        return;

    B17:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B19:
        if (w8 == 0) goto B31;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogError);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B33:
        if (x8 == 0) goto B76;
        if (x8 == 0) goto B76;
        TailCall(Sekai.MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId);

    B36:
        if (x21 == 0) goto B16;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x21 == 0) goto B72;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x21 == 0) goto B73;
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        MusicVocalAssetCacheInfoUpdater.AddCacheTargetMusicVocalId(/* … */);
        goto B44;

    B61:
        if (x21 == 0) goto B69;

    B62:
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);

    B69:
        if (x20 != 0) goto B77;
        if (w22 != 0) goto B7;
        goto B16;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B62;
        goto B69;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AddCacheTargetMusicVocalId(int musicVocalId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Save()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = MusicCacheSettingDataModel.CacheNumType;
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Sekai.MusicCacheSettingData.SaveToStorage);

    B5:
        UnresolvedCall();
    }

}
