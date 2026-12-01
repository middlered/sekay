// Sekai.MusicAchievementsDialog
namespace Sekai;

class MusicAchievementsDialog
{
    static MusicAchievementsDialog()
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
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B8;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public MusicAchievementsDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public UniTask AddNewAchievements(int musicId, UserMusicAchievement[] newAchievements, UserMusicAchievement[] allAchievements, MusicDifficulty diff = (MusicDifficulty)1)
    {
        // Async MoveNext: 7764 bytes, 506 blocks, 176 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x4
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x4
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x4
        // Async call: Sekai.MusicAchievementsCell.PlayAnimation x4
        // Async call: Sekai.MusicAchievementsDialog.SetUp x1
        // Async call: Sekai.MusicAchievementsDialog.<>c__DisplayClass16_0..ctor x1
        // Async call: Sekai.MusicAchievementsDialog.<>c__DisplayClass16_1..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x8
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
        // Async call: System.Object..ctor x2
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x8
        // Async call: System.TimeSpan.FromSeconds x4
        // Generated implementations: 8, 8808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void ChangeTab(MusicDifficulty diff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicAchievementsDialog.SetDifficultyComboData(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    private List<Tuple<int, int, int>> GetComboByDifficulty(MusicDifficulty diff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool IsClearAchievements(int id)
    {
        if (x8 == 0) goto B6;
        if (ArmCondition.LT) goto B6;

    B3:
        if (x10 == 0) goto B7;
        // cmp w10, w1
        // ccmp w9, #0, #4, ne
        if (ArmCondition.NE) goto B3;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B3:
        TailCall(Sekai.Common1ButtonDialog.OnClickOK);

    B4:
        return;
    }

    private void SetDifficultyComboData(List<Tuple<int, int, int>> difficultyList)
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

    B2:
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B12;
        // cmp w10, #1
        if (ArmCondition.LT) goto B12;

    B9:
        if (x11 == 0) goto B62;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B9;
        goto B13;

    B12:

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B62;
        MusicAchievementsCell.Setup(/* … */);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B24;
        // cmp w10, #1
        if (ArmCondition.LT) goto B24;

    B21:
        if (x11 == 0) goto B62;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B21;
        goto B25;

    B24:

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B62;
        MusicAchievementsCell.Setup(/* … */);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B36;
        // cmp w10, #1
        if (ArmCondition.LT) goto B36;

    B33:
        if (x11 == 0) goto B62;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B33;
        goto B37;

    B36:

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B62;
        MusicAchievementsCell.Setup(/* … */);
        if (x0 == 0) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B48:
        if (w8 == 0) goto B45;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        System.String.Format(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B58;
        // cmp w10, #1
        if (ArmCondition.LT) goto B58;

    B55:
        if (x11 == 0) goto B62;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B55;
        goto B59;

    B58:

    B59:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B62;
        MusicAchievementsCell.Setup(/* … */);
        return;

    B62:
        UnresolvedCall();
    }

    private void SetScoreRankData(List<Tuple<string, int, int>> rankList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B11;
        // cmp w10, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x11 == 0) goto B48;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B8;
        goto B12;

    B11:

    B12:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        MusicAchievementsCell.Setup(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B22;
        // cmp w10, #1
        if (ArmCondition.LT) goto B22;

    B19:
        if (x11 == 0) goto B48;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B19;
        goto B23;

    B22:

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        MusicAchievementsCell.Setup(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B33;
        // cmp w10, #1
        if (ArmCondition.LT) goto B33;

    B30:
        if (x11 == 0) goto B48;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B30;
        goto B34;

    B33:

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        MusicAchievementsCell.Setup(/* … */);
        if (x0 == 0) goto B48;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B44;
        // cmp w10, #1
        if (ArmCondition.LT) goto B44;

    B41:
        if (x11 == 0) goto B48;
        // cmp w11, w8
        // ccmp x10, #0, #4, ne
        if (ArmCondition.NE) goto B41;
        goto B45;

    B44:

    B45:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B48;
        MusicAchievementsCell.Setup(/* … */);
        return;

    B48:
        UnresolvedCall();
    }

    public void SetUp(int musicId, UserMusicAchievement[] achievements, MusicDifficulty diff = (MusicDifficulty)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x22 == 0) goto B15;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        MusicAchievementsDialog.SetupMusicDifficultyComboDic(/* … */);
        MusicAchievementsDialog.SetupUI(/* … */);
        if (x23 == 0) goto B15;
        if (x24 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B9:
        MusicAchievementsDialog.SetupCombo(/* … */);
        MusicAchievementsDialog.SetupScoreRank(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B9;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        MusicAchievementsDialog.SetDifficultyComboData(/* … */);
        MusicAchievementsDialog.SetScoreRankData(/* … */);
        MusicAchievementsDialog.TabClick(/* … */);
        MusicAchievementsDialog.SetupAppendTab(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        MusicAchievementsTab.Open(/* … */);
        return;

    B14:
        TailJumpIndirect(x2);

    B15:
        UnresolvedCall();
    }

    private void SetupAppendTab(MasterMusicAllModel musicAllModel)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B18;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B12:
        if (x19 == 0) goto B19;
        _ = MasterMusicAllModel.ExistsAppend;
        if (w0 == 0) goto B16;
        if (x20 == 0) goto B19;
        MusicAchievementsTab.Show(/* … */);
        goto B18;

    B16:
        if (x20 == 0) goto B19;
        MusicAchievementsTab.Hide(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupCombo(MasterMusicAllModel musicAllModel, MasterMusicAchievement ac)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = MasterMusicAchievement.MusicDifficulty;
        if (x21 == 0) goto B15;
        MasterMusicAllModel.ExistDifficulty(/* … */);
        if (w0 == 0) goto B14;
        _ = MasterMusicAllModel.Id;
        _ = MasterMusicAchievement.MusicDifficulty;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicUtility.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B15;
        _ = MasterMusicAchievement.MusicDifficulty;
        if (x20 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Single.Parse(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        // fcmp s9, s0
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupMusicDifficultyComboDic(MasterMusicAllModel musicAllModel)
    {
        // Generated implementations: 2, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        _ = MasterMusicAllModel.MusicDifficulties;
        if (w8 == 0) goto B9;
        if (x21 == 0) goto B10;

    B5:
        if (w8 == 0) goto B13;

    B6:
        if (x22 == 0) goto B14;

    B7:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B7;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B8;

    B17:
        UnresolvedCall();
    }

    private void SetupScoreRank(MasterMusicAllModel musicAllModel, MasterMusicAchievement ac)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetupUI(MasterMusicAllModel musicAllModel)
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
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Type.GetTypeFromHandle(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Enum.ToObject(/* … */);
        if (x0 == 0) goto B24;
        // cmp x8, x9
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        if (x20 == 0) goto B25;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        MusicAchievementsTab.Setup(/* … */);
        goto B4;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        MusicAchievementsTab.Open(/* … */);
        return;

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TabClick(MusicDifficulty diff)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        MusicAchievementsTab.Close(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        MusicAchievementsDialog.ChangeTab(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TabEnable(bool b)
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

    B2:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B40;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B42;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B16;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B44;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B28;

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
        goto B45;

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        UnresolvedCall();
        goto B45;

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B62;
        goto B62;
        goto B62;
        goto B66;
        goto B66;
        goto B66;
        goto B58;
        goto B62;
        goto B66;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B38;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B70;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B26;
        goto B68;

    B65:
        UnresolvedCall();
        goto B70;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

}
