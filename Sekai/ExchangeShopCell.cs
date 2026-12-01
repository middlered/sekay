// Sekai.ExchangeShopCell
namespace Sekai;

class ExchangeShopCell
{
    public ExchangeShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnClickDetailOK()
    {
        return;
    }

    private void SetThumbnailSize(Vector3 size)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localScale);

    B3:
        UnresolvedCall();
    }

    public void Setup(ExchangeShopCell.ViewData data)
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
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B43;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B43;
        if (x8 == 0) goto B44;
        if (w9 == 0) goto B45;
        if (x0 == 0) goto B44;
        ExchangeShopCellMultipleMeansCostView.Setup(/* … */);
        if (x8 == 0) goto B44;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x24 == 0) goto B44;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        goto B16;

    B14:
        if (x8 == 0) goto B44;

    B16:
        if (x21 == 0) goto B44;
        CallIndirect(x9);
        if (x24 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B44;
        ExchangeShopCell.SetupThumbnail(/* … */);
        ExchangeShopCell.SetupRefreshAt(/* … */);
        if (x0 == 0) goto B44;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (x0 == 0) goto B44;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B44;
        if (w8 == 0) goto B26;
        if (x8 == 0) goto B44;
        // cmp w8, #0
        if (x0 != 0) goto B27;
        goto B44;

    B26:
        if (x0 == 0) goto B44;

    B27:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B29;
        goto B31;

    B29:
        if (x8 == 0) goto B44;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B44;
        CallIndirect(x9);
        if (w23 == 0) goto B38;

    B35:
        if (x0 == 0) goto B44;
        UI.UIPartsIconInfoView.Hide(/* … */);
        if (x0 != 0) goto B42;
        goto B44;

    B38:
        if (x8 == 0) goto B44;
        if (w8 == 0) goto B35;
        if (x0 == 0) goto B44;
        UI.UIPartsIconInfoView.Show(/* … */);
        if (x0 == 0) goto B44;

    B42:
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);

    B43:
        return;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
    }

    private void SetupRefreshAt()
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
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TimeUtility.GetNextMonthFirst(/* … */);
        goto B14;

    B9:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetActive(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.GetNextWeekFirst(/* … */);

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B21:
        if (w8 == 0) goto B39;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B24:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B27:
        // cmp w8, #2
        if (ArmCondition.LS) goto B39;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B40;

    B30:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B39;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B38;
        CallIndirect(x9);

    B33:
        return;

    B34:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x0 == 0) goto B38;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B38;
        TailJumpIndirect(x3);

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupThumbnail(UserResource resource, string thumbnailAssetBundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B4:
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        goto B16;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.Destroy(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UIPartsThumbnail.Stretch(/* … */);
        if (x20 == 0) goto B27;
        _ = UserResource.ResourceType;
        // cmp w0, #9
        if (ArmCondition.NE) goto B31;
        if (x0 == 0) goto B27;
        goto B25;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B27;

    B25:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_localScale);

    B27:
        UnresolvedCall();
    }

    public ExchangeShopCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<ExchangeShopCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<ExchangeShopCell> value)
    {
        TailCall(Unresolved);
    }

}
