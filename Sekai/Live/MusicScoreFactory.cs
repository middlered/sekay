// Sekai.Live.MusicScoreFactory
namespace Sekai.Live;

class MusicScoreFactory
{
    public MusicScoreFactory()
    {
        TailCall(System.Object..ctor);
    }

    public static MusicScore Create(LiveBootDataBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B20;
        if (x0 == 0) goto B42;
        Live.MusicScore.ResetNote(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B49;
        // cmp w10, #1
        if (ArmCondition.LT) goto B49;

    B47:
        if (x11 == 0) goto B20;
        if (ArmCondition.NE) goto B47;

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ReapplySetPairNotes(/* … */);
        if (x8 == 0) goto B20;
        return Result();

    B42:
        TailCall(Sekai.Live.MusicScoreFactory.Create);

    B20:
        UnresolvedCall();
    }

    public static MusicScore Create(int musicId, string musicDifficulty, bool isNeedComboNote = true, Nullable<bool> overrideMirror)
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

    B2:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w9 != 0) goto B9;
        goto B8;

    B7:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B15:
        if (w8 == 0) goto B28;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        goto B25;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B22:
        if (x23 == 0) goto B29;
        _ = UnityEngine.TextAsset.text;
        if (x22 == 0) goto B29;
        SUS.Converter.Convert(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B28:
        UnresolvedCall();
        goto B16;

    B29:
        UnresolvedCall();
    }

    public static MusicScore Create(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.TextAsset.text;
        if (x19 == 0) goto B9;
        TailCall(Sekai.SUS.Converter.Convert);

    B9:
        UnresolvedCall();
    }

    public static MusicScore CreateDifficultyOnly(int musicId, string loadDifficulty, bool isNeedComboNote = false, Nullable<bool> overrideMirror)
    {
        TailCall(Sekai.Live.MusicScoreFactory.Create);
    }

    public static string GetInfoSusText(string abName, string loadDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B6;

    B4:
        TailCall(UnityEngine.TextAsset.get_text);

    B5:
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 != 0) goto B4;

    B6:
        return Result();
    }

    public static void InjectSkillFeverFromInfoScore(int musicId, string feverDifficulty, MusicScore musicScore)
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
        if (x19 == 0) goto B34;
        // cmp w22, #1
        if (ArmCondition.LT) goto B34;
        System.String.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 == 0) goto B34;
        Live.MusicScoreFactory.Create(/* … */);
        if (x0 != 0) goto B8;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        Live.MusicScoreFactory.Create(/* … */);

    B8:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetLiveMusicScoreName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (w8 == 0) goto B16;
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B17;

    B14:
        _ = UnityEngine.TextAsset.text;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B22;

    B16:
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 != 0) goto B14;

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B18:
        UnresolvedCall();
        CallConstructor<SUS.Converter>(/* … */);
        if (x23 == 0) goto B39;
        SUS.Converter.Convert(/* … */);
        if (x0 == 0) goto B22;
        if (x9 != 0) goto B42;
        goto B46;

    B22:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B24:
        if (w8 == 0) goto B37;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);
        if (x9 == 0) goto B46;

    B42:
        // cmp w10, #1
        if (ArmCondition.LT) goto B46;

    B44:
        if (x11 == 0) goto B39;
        if (ArmCondition.NE) goto B44;

    B46:
        if (w8 == 0) goto B49;
        if (w9 != 0) goto B51;
        goto B50;

    B49:
        if (w9 != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.BuildMergedSkillFeverEvents(/* … */);
        if (x0 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();

    B34:
        return;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B39:
        UnresolvedCall();
    }

}
