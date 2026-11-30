// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectDetailView
{
    public MysekaiConvertFurnitureItemSelectDetailView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        return;
    }

    private void OnChangedConvertCount(int count)
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.Setup(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupView);

    B2:
        UnresolvedCall();
    }

    public void Refresh()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupView);
    }

    public void Setup(MysekaiConvertFurnitureItemSelectDetailViewModel viewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupView);
    }

    private void SetupBalloon()
    {
        if (x0 == 0) goto B17;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B17;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.ShowsNotEnoughResourceBalloon(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B17;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B6:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B9:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B16;

    B10:
        if (x0 == 0) goto B17;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B17;
        Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.GetShortenByJoinedPassMessage(/* … */);
        if (x19 == 0) goto B17;
        TailCall(Sekai.UIPartsBalloon.set_MessageText);

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B15:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B10;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupConsumedResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x8 == 0) goto B11;
        if (x23 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.MysekaiConvertFurnitureConsumedResourceCell.Setup(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B6;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupConvertStartButton()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    private void SetupConvertTimeString()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiConvertFixtureSlotView.SetupEmpty(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x20 == 0) goto B22;
        UI.UIPartsSelectCost.Setup(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.CustomImage.Hide(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.Hide(/* … */);
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.Hide(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UIPartsBalloon.set_Enable(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B22:
        UnresolvedCall();
    }

    private void SetupEndAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B20;

    B11:
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.GetEndAtMessage(/* … */);
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B16:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.CustomTextMesh.Show);

    B19:
        CallIndirect(x8);
        if (w0 != 0) goto B11;

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.CustomTextMesh.Hide);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupInfo()
    {
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B12:
        if (x20 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B21:
        if (x20 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B30:
        return;

    B31:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B32:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupLocked);

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B34:
        if (x0 == 0) goto B38;

    B35:
        TailCall(UnityEngine.GameObject.SetActive);

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B37:
        if (x0 != 0) goto B35;

    B38:
        UnresolvedCall();
    }

    private void SetupLocked()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B5:
        UnresolvedCall();
    }

    private void SetupObtainedResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B46;
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B12;
        goto B46;

    B11:
        CallIndirect(x8);
        if (x20 == 0) goto B46;

    B12:
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B46;
        if (x20 == 0) goto B46;
        if (x21 == 0) goto B18;
        Mysekai.UIPartsMysekaiConvertItem.SetupImage(/* … */);
        Mysekai.UIPartsMysekaiConvertItem.SetupThumbnail(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 != 0) goto B20;
        goto B46;

    B18:
        if (x0 == 0) goto B46;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B46;

    B20:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B46;
        if (x20 == 0) goto B29;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B30;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B37;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B42;

    B29:
        return;

    B30:
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.GT) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B46;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B37:
        // cmp w8, #1
        if (ArmCondition.HI) goto B29;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        TailCall(Sekai.Mysekai.MysekaiBlueprintRandomBoxCategoryGroup.Setup);

    B42:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B46;
        TailCall(Sekai.Mysekai.MysekaiRecordRandomBoxCategoryGroup.Setup);

    B46:
        UnresolvedCall();
    }

    private void SetupRemainingCount()
    {
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B9:
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B18:
        if (x21 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 != 0) goto B37;
        goto B40;

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B29:
        if (x8 == 0) goto B40;
        if (x0 != 0) goto B35;
        goto B40;

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B33:
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B40;

    B35:
        TailCall(Sekai.UI.CustomImage.Hide);

    B36:
        CallIndirect(x8);
        if (x20 == 0) goto B40;

    B37:
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.RemainingCountInfo.SetCountText(/* … */);
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        TailCall(Sekai.UI.CustomImage.Show);

    B40:
        UnresolvedCall();
    }

    private void SetupResetAt()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B20;

    B11:
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.GetResetAtMessage(/* … */);
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B16:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.CustomTextMesh.Show);

    B19:
        CallIndirect(x8);
        if (w0 != 0) goto B11;

    B20:
        if (x20 == 0) goto B22;
        TailCall(Sekai.UI.CustomTextMesh.Hide);

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSelectConvertCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        Mysekai.MysekaiConvertUtility.GetOnceConvertibleCount(/* … */);
        if (x21 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B14;
        goto B19;

    B13:
        CallIndirect(x8);
        if (x8 == 0) goto B19;

    B14:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsSelectCost.ViewData>(/* … */);
        if (x0 == 0) goto B19;
        UI.UIPartsSelectCost.Setup(/* … */);
        // cmp w20, #1
        if (ArmCondition.GT) goto B18;
        if (x0 == 0) goto B19;
        TailCall(Sekai.UI.UIPartsSelectCost.SetSliderPositionOneValueMax);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if (x8 == 0) goto B9;
        if (x2 == 0) goto B8;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiConvertFixtureSlotView.Setup(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupObtainedResource(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupConsumedResource(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupSelectConvertCount(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupRemainingCount(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupResetAt(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupEndAt(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupInfo(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupBalloon);

    B8:
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.SetupEmpty);

    B9:
        UnresolvedCall();
    }

    private void SetupViewModel(MysekaiConvertFurnitureItemSelectDetailViewModel viewModel)
    {
        TailCall(Unresolved);
    }

    private void ShowLockedBalloon()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B2:
        UnresolvedCall();
    }

}
