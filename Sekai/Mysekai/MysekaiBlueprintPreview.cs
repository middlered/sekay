// Sekai.Mysekai.MysekaiBlueprintPreview
namespace Sekai.Mysekai;

class MysekaiBlueprintPreview
{
    public MysekaiBlueprintPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeColor()
    {
        if (x0 == 0) goto B4;
        Mysekai.FixtureController.HasColors(/* … */);
        if (w0 == 0) goto B4;
        Mysekai.MysekaiBlueprintPreview.GenerateCells(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    private void ColorSelectorSetup()
    {
        TailCall(Sekai.Mysekai.MysekaiBlueprintPreview.GenerateCells);
    }

    public void Dispose()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Object3DPreview.Release);

    B2:
        UnresolvedCall();
    }

    private void GenerateCells()
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (x0 == 0) goto B24;
        Mysekai.FixtureController.GetColors(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B24;
        if (w8 == 0) goto B7;
        // cmp w8, w9
        if (ArmCondition.GT) goto B8;
        goto B20;

    B7:
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LE) goto B20;

    B8:
        if (x21 == 0) goto B24;
        // cmp w8, #2
        if (ArmCondition.LT) goto B20;
        if (w8 != 0) goto B25;
        UnresolvedCall();
        if (x21 == 0) goto B24;

    B25:
        System.Linq.Enumerable.Repeat<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B27;
        if (x1 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x1 != 0) goto B31;

    B28:
        if (w10 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B24;
        FancyScrollView.CustomFancyScrollView<__Il2CppFullySharedGenericType, object>.UpdateData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        TailJumpIndirect(x3);

    B24:
        UnresolvedCall();
    }

    public string GetNameText()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public Texture GetPreviewTexture()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Object3DPreview.GetTexture);

    B2:
        UnresolvedCall();
    }

    public Nullable<int> GetSelectedMysekaiColorId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B15;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B15;
        if (x8 == 0) goto B17;
        // cmp w9, w10
        if (ArmCondition.GE) goto B15;
        // cmp w9, w10
        if (ArmCondition.HS) goto B18;
        if (x8 == 0) goto B17;
        goto B16;

    B14:
        return Result();

    B15:

    B16:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private void OnClickInfoButton()
    {
        if (x0 == 0) goto B6;
        _ = ApiData.MasterMysekaiBlueprint.MysekaiCraftType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B5;
        if (w0 != 0) goto B7;

    B4:
        TailCall(Sekai.Mysekai.MysekaiBlueprintPreview.OpenFixtureDescriptionDialog);

    B5:
        TailCall(Sekai.Mysekai.MysekaiBlueprintPreview.OpenToolDescriptionDialog);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OpenFixtureDescriptionDialog(MasterMysekaiBlueprint blueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.GE) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x8 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B15;
        goto B21;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;

    B15:
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonusByFixtureId(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<MasterMysekaiFixtureGameCharacterGroupPerformanceBonusModel>(/* … */);
        if (x20 != 0) goto B19;
        goto B21;

    B18:
        if (x20 == 0) goto B21;

    B19:
        if (x21 == 0) goto B21;
        Mysekai.FixtureDescriptionDialog.Setup(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void OpenToolDescriptionDialog(MasterMysekaiBlueprint blueprint)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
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

    B18:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiBlueprintPreview.<>c__DisplayClass21_0>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B9;
        goto B10;

    B9:

    B10:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        System.Enum.ToString(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B17;
        ItemDetailDialog.Setup(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    public void ResetRotation()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.Object3DPreview.ResetRotation);

    B2:
        UnresolvedCall();
    }

    private void SelectCell(int index)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x8 == 0) goto B7;
        // cmp w9, w1
        if (ArmCondition.LS) goto B8;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.FixtureController.SetColorId);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void SetFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x21 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x0 == 0) goto B20;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B11:
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        Mysekai.FixtureController.HasColors(/* … */);
        if (w0 == 0) goto B18;
        Mysekai.MysekaiBlueprintPreview.GenerateCells(/* … */);
        if (x0 == 0) goto B20;
        goto B30;

    B18:
        if (x0 == 0) goto B20;

    B30:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void SetTool()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B10;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B8:
        if (x0 == 0) goto B15;
        UI.CustomButton.SetActive(/* … */);

    B10:
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailJumpIndirect(x3);

    B15:
        UnresolvedCall();
    }

    public UniTask SetupAsync(MasterMysekaiBlueprint masterMysekaiBlueprint)
    {
        // Async MoveNext: 1108 bytes, 77 blocks, 31 conditional branches.
        // Async call: Sekai.ApiData.MasterMysekaiBlueprint.get_MysekaiCraftType x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprintPreview.SetFixture x1
        // Async call: Sekai.Mysekai.MysekaiBlueprintPreview.SetTool x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupEmpty()
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
