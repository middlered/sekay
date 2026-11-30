// Sekai.DifficultySelect
namespace Sekai;

class DifficultySelect
{
    public DifficultySelect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ConfirmDifficulty(MusicDifficulty musicDifficulty)
    {
        if (x22 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B4;

    B3:
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.GE) goto B9;

    B4:
        if (x21 == 0) goto B10;
        // cmp w8, w20
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        DifficultySelectButtonBase.SetupView(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B4;

    B9:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B10:
        UnresolvedCall();
    }

    public void ConfirmDifficulty(MusicDifficulty[] musicDifficulties)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B5:
        CallIndirect(x9);
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;

    B6:
        if (x21 == 0) goto B12;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        DifficultySelectButtonBase.SetupView(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B6;

    B11:
        DifficultySelect.DisableDisallowed(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void DisableDisallowed()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B8;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B8:
        if (x20 == 0) goto B12;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        CallIndirect(x9);
        goto B7;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnClick(MusicDifficulty difficulty, bool saveDifficulty)
    {
        DifficultySelect.SelectDifficulty(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SelectDifficulty(MusicDifficulty musicDifficulty)
    {
        if (x23 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        // cmp w22, w20
        CallIndirect(x9);
        DifficultySelectButtonBase.SetupView(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B3;

    B7:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B8:
        UnresolvedCall();
    }

    public void SetAllowedDifficulties(MusicDifficulty[] allowed)
    {
        TailCall(Unresolved);
    }

    public void Setup(int musicId, MusicDifficulty selectedMusicDifficulty)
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
        if (x25 == 0) goto B15;
        // cmp w8, #1
        if (x21 == 0) goto B12;
        if (ArmCondition.LT) goto B13;

    B7:
        if (x22 == 0) goto B15;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        DifficultySelectButtonBase.Setup(/* … */);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        // cmp w23, w20
        CallIndirect(x9);
        DifficultySelectButtonBase.SetupView(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B7;
        goto B13;

    B12:
        if (ArmCondition.GE) goto B14;

    B13:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B14:

    B15:
        UnresolvedCall();
    }

    public void SetupEmpty(MusicDifficulty selectedMusicDifficulty, bool isSelectable = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x22 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w26, w21
        CallIndirect(x9);
        // cmp w25, w8
        if (ArmCondition.LT) goto B5;

    B7:
        TailCall(Sekai.DifficultySelect.DisableDisallowed);

    B8:
        UnresolvedCall();
    }

    public Action<MusicDifficulty> get_OnClickDifficulty()
    {
        return Result();
    }

    public void set_OnClickDifficulty(Action<MusicDifficulty> value)
    {
        TailCall(Unresolved);
    }

}
