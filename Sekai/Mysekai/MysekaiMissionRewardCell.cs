// Sekai.Mysekai.MysekaiMissionRewardCell
namespace Sekai.Mysekai;

class MysekaiMissionRewardCell
{
    public MysekaiMissionRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MysekaiMissionRewardDetailData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B17;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x20 != 0) goto B12;
        goto B23;

    B9:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        Mysekai.MysekaiResourceUtility.CreatePlayerStatusThumbnail(/* … */);
        if (x8 == 0) goto B23;
        Mysekai.MysekaiResourceUtility.GetPlayerStatusWord(/* … */);
        if (x20 == 0) goto B23;

    B12:
        goto B16;

    B13:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;

    B16:
        UI.CustomTextMesh.SetText(/* … */);

    B17:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B19:
        if (x19 == 0) goto B23;
        TailCall(Sekai.UIPartsThumbnail.Stretch);

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

}
