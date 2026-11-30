// Sekai.BeginnerMissionCell
namespace Sekai;

class BeginnerMissionCell
{
    public BeginnerMissionCell()
    {
        TailCall(Sekai.MissionCellBase..ctor);
    }

    public void SetAllProgress(int currentProgress, int maxProgress)
    {
        TailCall(Sekai.MissionCellBase.SetProgress);
    }

    private void SetReward(BeginnerMissionCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        if (x23 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B9;

    B6:
        _ = MissionCellBase.RewardThumbnailRoot;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B21;
        UIPartsThumbnail.Stretch(/* … */);

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B8;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B6;
        if (x27 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B17:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        _ = MissionCellBase.RewardThumbnailRoot;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B21;
        UIPartsThumbnail.Stretch(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B17;
        goto B8;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void Setup(BeginnerMissionCell.ViewData viewData)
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
        UnresolvedCall();
        if (x20 == 0) goto B52;
        _ = MissionCellBase.RewardThumbnailRoot;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B52;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B7;

    B6:
        UnityEngine.Object.Destroy(/* … */);

    B7:
        if (x22 == 0) goto B48;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x22 == 0) goto B49;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        // cmp w10, w9
        if (ArmCondition.LO) goto B47;
        // cmp x8, x1
        if (ArmCondition.NE) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x22 != 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        // cmp w8, #0x11
        if (ArmCondition.NE) goto B45;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleNames.GetBeginnerMissionCompleteIcon(/* … */);
        System.String.Concat(/* … */);
        if (x23 == 0) goto B52;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x22 == 0) goto B52;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        goto B46;

    B45:
        BeginnerMissionCell.SetReward(/* … */);

    B46:
        MissionCellBase.SetProgress(/* … */);
        MissionCellBase.SetMissionContent(/* … */);
        MissionCellBase.SetCompleteLabel(/* … */);
        return;

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B28;
        goto B35;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public BeginnerMissionCell.ViewData get_viewData()
    {
        return Result();
    }

    private void set_viewData(BeginnerMissionCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
