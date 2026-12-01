// Sekai.MusicScoreMaker.OutGame.MusicScoreFilterModel
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreFilterModel
{
    public MusicScoreFilterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ApplyMaxPlayLevelByIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w9, w8
        if (ArmCondition.LE) goto B10;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void ApplyMinPlayLevelByIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w9, w8
        if (ArmCondition.GE) goto B10;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public MusicScoreFilterData BuildFilterData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private int ClampIndex(int index, int count)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        System.Math.Min(/* … */);
        TailCall(System.Math.Max);
    }

    public void Initialize(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRange(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterModel.SetPlayLevelRange);

    B4:
        UnresolvedCall();
    }

    public void InitializeFromModel(MusicScoreFilterData musicScoreFilterData, MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B28;
        MusicScoreMaker.OutGame.MusicScorePlayLevelRangeProvider.GetPlayLevelRange(/* … */);
        MusicScoreMaker.OutGame.MusicScoreFilterModel.SetPlayLevelRange(/* … */);
        if (x20 == 0) goto B28;
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B6:
        // cmp w21, w22
        if (ArmCondition.LE) goto B13;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w23, w22
        // cmp w23, w21
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w22
        if (ArmCondition.GT) goto B7;

    B13:
        // cmp w23, w22
        // cmp w23, w21
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w22
        if (ArmCondition.LE) goto B18;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Math.ThrowMinMaxException<__Il2CppFullySharedGenericType>(/* … */);

    B18:
        // cmp w27, w22
        // cmp w27, w21
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if ((w21 & (1UL << 31)) != 0) goto B23;
        if ((w0 & (1UL << 31)) != 0) goto B25;

    B22:
        goto B27;

    B23:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B22;

    B25:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void SetClearStatusByIndex(int index)
    {
        return;
    }

    public void SetFullComboRateTypeByIndex(int index)
    {
        return;
    }

    public void SetMaxFullComboRateByText(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        // cmp w8, w0
        if (ArmCondition.LE) goto B7;

    B7:
        return;
    }

    public void SetMinFullComboRateByText(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        System.Math.Max(/* … */);
        // cmp w8, w0
        if (ArmCondition.GE) goto B7;

    B7:
        return;
    }

    public void SetOnlyDerivativeAllowedByIndex(int index)
    {
        // cmp w1, #1
        return;
    }

    private void SetPlayLevelRange(int min, int max)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Max(/* … */);
        System.Linq.Enumerable.Range(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        MusicScoreMaker.OutGame.MusicScoreFilterModel.ApplyMinPlayLevelByIndex(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreFilterModel.ApplyMaxPlayLevelByIndex);
    }

    public void SetReviewCountByText(string text)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        System.Int32.TryParse(/* … */);
        if (w0 != 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B2;

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Math.Max(/* … */);
        return;
    }

    public void SetReviewCountTypeByIndex(int index)
    {
        return;
    }

    public Defines.ClearStatusFilterType get_ClearStatus()
    {
        return Result();
    }

    public Defines.FullComboRateFilterType get_FullComboRateFilterType()
    {
        return Result();
    }

    public int get_MaxFullComboRate()
    {
        return Result();
    }

    public int get_MaxPlayLevel()
    {
        return Result();
    }

    public int get_MaxPlayLevelIndex()
    {
        return Result();
    }

    public int get_MinFullComboRate()
    {
        return Result();
    }

    public int get_MinPlayLevel()
    {
        return Result();
    }

    public int get_MinPlayLevelIndex()
    {
        return Result();
    }

    public bool get_OnlyDerivativeAllowed()
    {
        return Result();
    }

    public List<int> get_PlayLevelList()
    {
        return Result();
    }

    public int get_ReviewCount()
    {
        return Result();
    }

    public Defines.ReviewCountFilterType get_ReviewCountFilter()
    {
        return Result();
    }

    private void set_ClearStatus(Defines.ClearStatusFilterType value)
    {
        return;
    }

    private void set_FullComboRateFilterType(Defines.FullComboRateFilterType value)
    {
        return;
    }

    private void set_MaxFullComboRate(int value)
    {
        return;
    }

    private void set_MaxPlayLevel(int value)
    {
        return;
    }

    private void set_MaxPlayLevelIndex(int value)
    {
        return;
    }

    private void set_MinFullComboRate(int value)
    {
        return;
    }

    private void set_MinPlayLevel(int value)
    {
        return;
    }

    private void set_MinPlayLevelIndex(int value)
    {
        return;
    }

    private void set_OnlyDerivativeAllowed(bool value)
    {
        return;
    }

    private void set_PlayLevelList(List<int> value)
    {
        TailCall(Unresolved);
    }

    private void set_ReviewCount(int value)
    {
        return;
    }

    private void set_ReviewCountFilter(Defines.ReviewCountFilterType value)
    {
        return;
    }

}
