// Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreDetailInfoViewData
{
    public MusicScoreDetailInfoViewData()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.ApplyEmpty);
    }

    public void Apply(MusicScoreData musicScoreData)
    {
        if (x1 == 0) goto B2;
        UnresolvedCall();
        Utility.UserDataUtility.GetDisplayUserName(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.GetTagNames(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.Apply(/* … */);
        return;

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.ApplyEmpty);
    }

    public void Apply(string musicScoreId, long authorId, string musicScoreTitle, MusicDifficulty musicScoreDifficulty, MusicClearStatus clearStatus, int musicScoreLevel, string musicScoreCreator, int playCount, float fullComboRate, string[] tagNames, string musicScoreComment, bool showBaseMusicScoreMarker, bool showDerivativeAllowedMarker, bool isOfficial, bool isPlus = false)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        goto B4;

    B3:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp x20, x8
        if (ArmCondition.NE) goto B8;

    B7:
        goto B12;

    B8:
        // cmp w8, #0x10
        if (ArmCondition.LE) goto B10;
        // cmp w8, #0x11
        // ccmp w8, #0x16, #4, ne
        goto B11;

    B10:
        // cmp w8, #0xa
        // ccmp w8, #0x10, #4, ne

    B11:

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void ApplyContentType(Defines.ContentType contentType)
    {
        return;
    }

    public void ApplyEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B4:
        if (w8 == 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B6:
        UnresolvedCall();

    B12:
        MusicScoreMaker.OutGame.MusicScoreDetailInfoViewData.Apply(/* … */);
        return;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B12;
    }

    private string[] GetTagNames(int[] tagIdArray, bool isOfficial)
    {
        // Generated implementations: 1, 96 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B9;
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B5:
        if (w8 == 0) goto B30;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        goto B42;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        MasterDataManager.GetMasterCustomMusicScoreTags(/* … */);
        if (x21 == 0) goto B45;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x22 == 0) goto B45;
        if (x19 == 0) goto B19;
        goto B16;

    B15:
        // cmp x24, x8
        if (ArmCondition.GE) goto B21;

    B16:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B45;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B15;

    B19:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 != 0) goto B44;
        // cmp x24, x8
        if (ArmCondition.LT) goto B19;

    B21:
        if ((w20 & (1UL << 0)) == 0) goto B24;
        if (x19 != 0) goto B37;
        goto B45;

    B24:
        if (w8 == 0) goto B32;
        if (x20 == 0) goto B33;

    B26:
        if (x19 != 0) goto B36;
        goto B45;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B32:
        UnresolvedCall();
        if (x20 != 0) goto B26;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B45;

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);

    B37:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        if (x20 == 0) goto B47;

    B40:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B43;
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B40;

    B42:
        return Result();

    B43:
        UnresolvedCall();

    B44:
        if (x8 != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    private bool IsShowToCreatorButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp x20, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        // cmp w8, #0x11
        // ccmp w8, #0x16, #4, ne
        // cmp w8, #0xa
        // ccmp w8, #0x10, #4, ne
        // cmp w8, #0x10
        return Result();

    B9:
        UnresolvedCall();
    }

    public long get_AuthorId()
    {
        return Result();
    }

    public MusicClearStatus get_ClearStatus()
    {
        return Result();
    }

    public string get_Comment()
    {
        return Result();
    }

    public float get_FullComboRate()
    {
        return Result();
    }

    public bool get_IsPlus()
    {
        return Result();
    }

    public int get_PlayCount()
    {
        return Result();
    }

    public int get_ReviewCount()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_ReviewCountForDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        TailCall(System.Math.Min);

    B6:
        if (w8 != 0) goto B5;
        goto B4;
    }

    public string get_ScoreCreatorName()
    {
        return Result();
    }

    public MusicDifficulty get_ScoreDifficulty()
    {
        return Result();
    }

    public string get_ScoreId()
    {
        return Result();
    }

    public int get_ScoreLevel()
    {
        return Result();
    }

    public string get_ScoreTitle()
    {
        return Result();
    }

    public bool get_ShowBaseMusicScoreMarker()
    {
        return Result();
    }

    public bool get_ShowDerivativeAllowedMarker()
    {
        return Result();
    }

    public bool get_ShowToCreatorButton()
    {
        return Result();
    }

    public string[] get_TagNames()
    {
        return Result();
    }

    private void set_AuthorId(long value)
    {
        return;
    }

    private void set_ClearStatus(MusicClearStatus value)
    {
        return;
    }

    private void set_Comment(string value)
    {
        TailCall(Unresolved);
    }

    private void set_FullComboRate(float value)
    {
        return;
    }

    private void set_IsPlus(bool value)
    {
        return;
    }

    private void set_PlayCount(int value)
    {
        return;
    }

    private void set_ScoreCreatorName(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ScoreDifficulty(MusicDifficulty value)
    {
        return;
    }

    public void set_ScoreId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ScoreLevel(int value)
    {
        return;
    }

    private void set_ScoreTitle(string value)
    {
        TailCall(Unresolved);
    }

    private void set_ShowBaseMusicScoreMarker(bool value)
    {
        return;
    }

    private void set_ShowDerivativeAllowedMarker(bool value)
    {
        return;
    }

    private void set_ShowToCreatorButton(bool value)
    {
        return;
    }

    private void set_TagNames(string[] value)
    {
        TailCall(Unresolved);
    }

}
