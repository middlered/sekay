// Sekai.MasterMusicVocalModel
namespace Sekai;

class MasterMusicVocalModel
{
    public MasterMusicVocalModel(MasterMusicVocal masterMusicVocal)
    {
        // Generated implementations: 1, 100 bytes total.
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

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B50;
        if (w8 == 0) goto B10;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B11;

    B6:
        goto B15;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Debug.LogError);

    B10:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B6;

    B11:
        if (x8 == 0) goto B50;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);

    B15:
        if (x8 == 0) goto B50;
        if (w8 == 0) goto B19;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B20;

    B18:
        goto B31;

    B19:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B18;

    B20:
        if (x8 == 0) goto B50;
        if (x1 == 0) goto B30;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B24:
        if (w8 == 0) goto B48;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);

    B30:

    B31:
        if (x8 == 0) goto B50;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (x21 != 0) goto B38;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        // cmp w8, #4
        if (ArmCondition.NE) goto B44;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        WordingManager.Get(/* … */);
        goto B45;

    B44:
        MasterMusicVocalModel.GetVocalInfoStr(/* … */);

    B45:
        UnresolvedCall();
        return Result();

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B50:
        UnresolvedCall();
    }

    public bool ExistsCharacterByUnitType(UnitType unitType)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    private string GetVocalInfoStr()
    {
        // Generated implementations: 1, 36 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B7;

    B4:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B10;
        goto B92;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B92;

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
        if (x0 == 0) goto B83;
        goto B20;

    B18:
        UnityEngine.Debug.LogError(/* … */);

    B19:
        if (x21 == 0) goto B83;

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
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x21 == 0) goto B85;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if (x0 == 0) goto B84;
        if (w8 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x8, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.EQ) goto B87;
        MasterDataManager.GetMasterOutsideCharacter(/* … */);
        if (x0 == 0) goto B48;
        goto B46;

    B40:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x8, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.EQ) goto B88;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B51;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        System.String.Format(/* … */);
        goto B46;

    B45:

    B46:
        if (x19 == 0) goto B86;
        System.Text.StringBuilder.AppendFormat(/* … */);
        goto B19;

    B48:
        if (x8 == 0) goto B90;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();
        goto B18;

    B51:
        if (x8 == 0) goto B89;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Debug.LogError(/* … */);
        goto B19;

    B55:
        if (x21 == 0) goto B63;

    B56:
        if (x9 == 0) goto B60;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;

    B60:
        UnresolvedCall();
        goto B62;

    B61:

    B62:
        CallIndirect(x8);

    B63:
        if (x20 != 0) goto B93;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B66;
        if (w22 != 0) goto B78;

    B66:
        if (x19 == 0) goto B92;
        CallIndirect(x9);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B76;
        if (x8 == 0) goto B79;
        if ((w8 & (1UL << 0)) == 0) goto B80;

    B70:
        if (w8 == 0) goto B81;

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        CP.LogUtility.LogError(/* … */);
        goto B78;

    B76:
        if (x20 == 0) goto B92;
        System.String.Substring(/* … */);

    B78:
        return Result();

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B80:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B83:
        UnresolvedCall();
        goto B91;

    B84:
        UnresolvedCall();
        goto B91;

    B85:
        UnresolvedCall();
        goto B91;

    B86:
        UnresolvedCall();
        goto B91;

    B87:
        UnresolvedCall();
        goto B91;

    B88:
        UnresolvedCall();
        goto B91;

    B89:
        UnresolvedCall();
        goto B91;

    B90:
        UnresolvedCall();

    B91:

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;
        goto B112;

    B112:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B56;
        goto B63;

    B116:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetVocalText()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w8, #4
        if (ArmCondition.NE) goto B5;

    B2:
        if (w8 == 0) goto B6;
        TailCall(Sekai.WordingManager.Get);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.EQ) goto B2;

    B5:
        TailCall(Sekai.MasterMusicVocalModel.GetVocalInfoStr);

    B6:
        UnresolvedCall();
        TailCall(Sekai.WordingManager.Get);
    }

    public ArchiveDisplayType get_ArchiveDisplayType()
    {
        return Result();
    }

    public long get_ArchivePublishedAt()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_AssetBundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_Caption()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<MasterMusicVocalCharacterModel> get_Characters()
    {
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsStreamingLiveVersion()
    {
        // cmp w8, #6
        return Result();
    }

    public bool get_IsVirtualSingerVer()
    {
        // tst w8, #0xfffffffd
        return Result();
    }

    public int get_MusicId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public MusicVocalType get_MusicVocalType()
    {
        return Result();
    }

    public int get_ReleaseConditionId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Seq()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_SpecialSeasonId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_VocalText()
    {
        return Result();
    }

}
