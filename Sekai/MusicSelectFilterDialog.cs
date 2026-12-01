// Sekai.MusicSelectFilterDialog
namespace Sekai;

class MusicSelectFilterDialog
{
    public MusicSelectFilterDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private MusicSelectMVFilterType[] GetUnCheckedMVTypes()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B10;
        goto B6;

    B5:
        if (x8 == 0) goto B17;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B15;
        if (x9 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B10:
        // cmp w9, #1
        if (ArmCondition.LT) goto B15;

    B12:
        if (x11 == 0) goto B17;
        if ((w11 & (1UL << 0)) == 0) goto B17;
        // cmp w10, w9
        if (ArmCondition.LT) goto B12;

    B15:
        if (x19 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    private IEnumerator InitializeComponent()
    {
        // Generated implementations: 6, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnClearFilterSelectedIndexChanged(int index)
    {
        return;
    }

    protected override void OnClickOK()
    {
        MusicSelectFilterDialog.GetUnCheckedMVTypes(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnMusicFilterSelectedIndexChanged(int index)
    {
        return;
    }

    public void Setup(MusicSelectFilterSortDialogBase.SettingData settingData)
    {
        UnresolvedCall();
        MusicSelectFilterDialog.SetupMVFilterType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void Setup(MusicSelectSortFilterData filterData)
    {
        if (x1 == 0) goto B4;
        _ = MusicSelectSortFilterData.ClearFilterType;
        _ = MusicSelectSortFilterData.MusicFilterType;
        _ = MusicSelectSortFilterData.UnCheckedFilterMVTypes;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.EnableToggle(/* … */);
        goto B10;

    B8:
        if (x0 == 0) goto B4;
        UI.CustomIndexToggleGroup.DisableToggle(/* … */);

    B10:
        MusicSelectFilterDialog.SetupMVFilterType(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B4:
        UnresolvedCall();
    }

    private void SetupExistCustomScoreToggle(bool enable)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.EnableToggle);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomIndexToggleGroup.DisableToggle);

    B5:
        UnresolvedCall();
    }

    private void SetupMVFilterType()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        if (x8 == 0) goto B9;

    B5:
        // cmp w9, w10
        if (ArmCondition.GE) goto B10;
        if (ArmCondition.HS) goto B11;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B9;
        UIPartsCheckBox.set_Check(/* … */);
        if (x8 != 0) goto B5;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
