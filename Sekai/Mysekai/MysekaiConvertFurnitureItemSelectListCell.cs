// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectListCell
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectListCell
{
    public MysekaiConvertFurnitureItemSelectListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void RefreshFrame()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsItemThumbnail.set_VisibleFrame);

    B3:
        UnresolvedCall();
    }

    public void Setup(MysekaiConvertFurnitureItemSelectListCellData cellData)
    {
        UnresolvedCall();
        Mysekai.MysekaiConvertFurnitureItemSelectListCell.SetupObtainedItemThumbnail(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectListCell.SetupInfo(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectListCell.SetupSelectedButton(/* … */);
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsItemThumbnail.set_VisibleFrame);

    B3:
        UnresolvedCall();
    }

    private void SetupInfo()
    {
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B40;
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
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B40;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;

    B21:
        if (x20 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;

    B30:
        return;

    B31:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B32:
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B40;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Initialize);

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B36:
        if (x0 == 0) goto B40;

    B37:
        TailCall(UnityEngine.GameObject.SetActive);

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B39:
        if (x0 != 0) goto B37;

    B40:
        UnresolvedCall();
    }

    private void SetupObtainedItemThumbnail()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x21 == 0) goto B7;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B8;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B12;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B21;

    B7:
        return;

    B8:
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LE) goto B17;
        if (x20 == 0) goto B27;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B7;

    B12:
        // cmp w8, #2
        if (ArmCondition.NE) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B31;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B7;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B28;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B7;

    B21:
        if (x0 == 0) goto B29;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B7;

    B23:
        if (x20 == 0) goto B30;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B7;

    B25:
        UnresolvedCall();
        goto B45;

    B26:
        UnresolvedCall();
        goto B45;

    B27:
        UnresolvedCall();
        goto B45;

    B28:
        UnresolvedCall();
        goto B45;

    B29:
        UnresolvedCall();
        goto B45;

    B30:
        UnresolvedCall();
        goto B45;

    B31:
        UnresolvedCall();
        goto B45;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B38;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CP.LogUtility.LogException(/* … */);
        if (x0 == 0) goto B46;
        UIPartsThumbnail.set_Enabled(/* … */);
        return;

    B44:
        UnresolvedCall();
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupSelectedButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B19;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B17;

    B13:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B14:
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        goto B18;

    B17:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);

    B18:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B19:
        UnresolvedCall();
    }

    private void ShowDetailDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiConvertItemDetailDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void ShowLockedBalloon()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B5:
        UnresolvedCall();
    }

}
