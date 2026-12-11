// Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel
namespace Sekai.MusicScoreMaker.OutGame.Publish;

class MusicScorePublishConfirmModel
{
    public MusicScorePublishConfirmModel(MusicScoreMakerData musicScoreData, bool hasBaseMusicScore, MusicDifficulty recommendedDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePublishRequestData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.HasThreeOrMoreJudgmentNotesAtSameTicks(/* … */);
        // cmp w0, #0
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.ApplyValidDifficulty(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.ApplySelectedDifficulty);

    B6:
        UnresolvedCall();
    }

    public void ApplyDerivativeAllowed(bool isAllowed)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyIsDerivativeAllowed);

    B2:
        UnresolvedCall();
    }

    public void ApplyDescription(string description)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyDescription);

    B2:
        UnresolvedCall();
    }

    private void ApplyPlayLevel(int playLevel, bool isPlus)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyPlayLevel);

    B2:
        UnresolvedCall();
    }

    public void ApplyPlayLevelByIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B7;
        if (x0 == 0) goto B8;
        // cmp w8, w20
        if (ArmCondition.LE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyPlayLevel(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ApplySelectedDifficulty(MusicDifficulty difficulty)
    {
        // Generated implementations: 1, 372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider>(/* … */);
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.NE) goto B17;
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.GetPlayLevelRangeForRecommend(/* … */);
        goto B18;

    B17:
        if (x1 == 0) goto B10;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRange(/* … */);

    B18:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Math.Max(/* … */);
        System.Linq.Enumerable.Range(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.ApplyPlayLevelByIndex);

    B10:
        UnresolvedCall();
    }

    public void ApplySelectedTags(int[] tagIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B12;
        // cmp w2, #1
        if (ArmCondition.LT) goto B6;
        System.Array.Clear(/* … */);

    B6:
        if (x19 == 0) goto B13;

    B7:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);

    B10:
        if (x20 == 0) goto B19;

    B11:
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyTagIdArray);

    B12:
        if (x19 != 0) goto B7;

    B13:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B15:
        if (w8 == 0) goto B22;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (x20 != 0) goto B11;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;
    }

    public void ApplyTitle(string title)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyTitle);

    B2:
        UnresolvedCall();
    }

    private void ApplyValidDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.Publish.MusicScorePublishConfirmModel.CreateBasicDifficultyRange(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    private IEnumerable<MusicDifficulty> CreateBasicDifficultyRange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        // cmp w20, w0
        if (ArmCondition.GT) goto B12;
        if (x19 == 0) goto B10;
        goto B8;

    B7:
        // cmp w20, w21
        if (ArmCondition.GT) goto B12;

    B8:
        Extensions.MusicDifficultyExtensions.IsValid(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        goto B7;

    B10:
        Extensions.MusicDifficultyExtensions.IsValid(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        // cmp w20, w21
        if (ArmCondition.LE) goto B10;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private ValueTuple<int, int> GetPlayLevelRangeForRecommend(MusicScorePlayLevelRangeProvider provider)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRange(/* … */);
        // cmp w8, #5
        if (ArmCondition.NE) goto B7;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRange(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Math.Max(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool IsAllowedToPublish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B11;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x8 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w19, w8
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public void RemoveTag(int tagId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B6;
        MusicScoreMaker.OutGame.MusicScorePublishRequestData.ApplyTagIdArray(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public List<ValueTuple<int, bool>> get_PlayLevelList()
    {
        return Result();
    }

    public MusicScorePublishRequestData get_PublishRequestData()
    {
        return Result();
    }

    public List<int> get_SelectedTagIds()
    {
        return Result();
    }

    public MusicDifficulty[] get_ValidDifficulties()
    {
        return Result();
    }

    private void set_PlayLevelList(List<ValueTuple<int, bool>> value)
    {
        TailCall(Unresolved);
    }

    private void set_PublishRequestData(MusicScorePublishRequestData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedTagIds(List<int> value)
    {
        TailCall(Unresolved);
    }

    private void set_ValidDifficulties(MusicDifficulty[] value)
    {
        TailCall(Unresolved);
    }

}
