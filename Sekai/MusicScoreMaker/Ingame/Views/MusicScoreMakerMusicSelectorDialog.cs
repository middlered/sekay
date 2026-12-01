// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerMusicSelectorDialog
{
    public MusicScoreMakerMusicSelectorDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public string GetSelectedDifficulty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        if ((w20 & (1UL << 31)) != 0) goto B11;
        _ = TMPro.TMP_Dropdown.options;
        if (x0 == 0) goto B14;
        // cmp w20, w8
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B14;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    public int GetSelectedMusicId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if ((w1 & (1UL << 31)) != 0) goto B9;
        if (x0 == 0) goto B12;
        // cmp w1, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public int GetSelectedVocalId()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.<>c__DisplayClass15_0>(/* … */);
        if (x8 == 0) goto B18;
        if ((w1 & (1UL << 31)) != 0) goto B14;
        if (x0 == 0) goto B18;
        // cmp w1, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        _ = TMPro.TMP_Dropdown.options;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x21 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        return Result();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogError(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private void OnChangeMusic(int musicIndex)
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.OnChangeMusic);

    B3:
        UnresolvedCall();
    }

    private void OnChangeMusic(int musicIndex, int selectedVocalValue, int selectedDifficultyValue)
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
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B32;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x24 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B32;
        TMPro.TMP_Dropdown.set_options(/* … */);
        if ((w21 & (1UL << 31)) != 0) goto B15;
        if (x22 == 0) goto B32;
        _ = TMPro.TMP_Dropdown.options;
        if (x0 == 0) goto B32;
        // cmp w8, w21
        goto B17;

    B15:
        if (x22 == 0) goto B32;

    B17:
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (w8 == 0) goto B21;
        if (x1 == 0) goto B22;

    B19:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B25;
        goto B32;

    B21:
        UnresolvedCall();
        if (x1 != 0) goto B19;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B32;

    B25:
        TMPro.TMP_Dropdown.set_options(/* … */);
        if ((w19 & (1UL << 31)) != 0) goto B29;
        if (x20 == 0) goto B32;
        _ = TMPro.TMP_Dropdown.options;
        if (x0 == 0) goto B32;
        // cmp w8, w19
        goto B31;

    B29:
        if (x20 == 0) goto B32;

    B31:
        TMPro.TMP_Dropdown.set_value(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    public void Setup(int modelMusicId, string modelDifficulty, int modelVocalId)
    {
        // Generated implementations: 6, 780 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B33;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.<>c__DisplayClass9_0>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x1 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B32;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x1 != 0) goto B18;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B32;
        TMPro.TMP_Dropdown.set_options(/* … */);
        if (x8 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x21 == 0) goto B32;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if ((w8 & (1UL << 31)) != 0) goto B28;
        if (x21 == 0) goto B32;
        _ = TMPro.TMP_Dropdown.options;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x21 != 0) goto B30;
        goto B32;

    B28:
        if (x21 == 0) goto B32;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x21 == 0) goto B32;

    B30:
        _ = TMPro.TMP_Dropdown.options;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        TMPro.TMP_Dropdown.set_value(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerMusicSelectorDialog.SwitchUIVisibility);

    B32:
        UnresolvedCall();
    }

    private void SwitchUIVisibility(bool value)
    {
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    public float get_FillerSec()
    {
        if (x8 == 0) goto B2;
        System.Single.TryParse(/* … */);
        // cmp w0, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
