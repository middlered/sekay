// Sekai.Mysekai.MysekaiMissionCell
namespace Sekai.Mysekai;

class MysekaiMissionCell
{
    public MysekaiMissionCell()
    {
        TailCall(Sekai.MissionCellBase..ctor);
    }

    public void Setup(MysekaiMissionViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        _ = MissionCellBase.RewardThumbnailRoot;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B7;
        // cmp w9, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = MissionCellBase.RewardThumbnailRoot;
        Mysekai.MysekaiMissionUtility.CreateMissionRewardTopThumbnail(/* … */);
        if (x8 == 0) goto B12;

    B7:
        MissionCellBase.SetProgress(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        MissionCellBase.SetMissionContent(/* … */);
        if (x8 == 0) goto B12;
        MissionCellBase.SetCompleteLabel(/* … */);
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SetupCompleteLabelTexture(Texture texture)
    {
        if (x0 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void SetupOtherCount(int rewardCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.GE) goto B5;
        if (x20 == 0) goto B10;
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B10;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B10;
        UI.CustomTextMesh.SetActive(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public MysekaiMissionViewData get_Data()
    {
        return Result();
    }

    private void set_Data(MysekaiMissionViewData value)
    {
        TailCall(Unresolved);
    }

}
