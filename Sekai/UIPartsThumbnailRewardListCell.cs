// Sekai.UIPartsThumbnailRewardListCell
namespace Sekai;

class UIPartsThumbnailRewardListCell
{
    public UIPartsThumbnailRewardListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MasterResourceBox box)
    {
        if (x8 == 0) goto B5;
        if (w9 == 0) goto B6;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void Setup(UserResource resource)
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
        if (x8 == 0) goto B127;
        if (w9 == 0) goto B128;
        if (x0 == 0) goto B129;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B130;
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B8;

    B7:
        UnityEngine.Object.Destroy(/* … */);

    B8:
        if (x21 == 0) goto B124;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x21 == 0) goto B125;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if (x0 == 0) goto B126;
        // cmp w10, w9
        if (ArmCondition.LO) goto B123;
        // cmp x8, x1
        if (ArmCondition.NE) goto B123;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B28:

    B262:
        UnresolvedCall();
        if (x0 == 0) goto B37;
        if (x9 == 0) goto B263;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B263:
        UnresolvedCall();
        goto B264;

    B35:

    B264:
        CallIndirect(x9);

    B37:
        if (x21 != 0) goto B131;
        if (x20 == 0) goto B132;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x8 == 0) goto B133;
        if (w9 == 0) goto B134;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CostumeUtility.GetCostumeName(/* … */);
        if (x19 == 0) goto B135;
        UI.CustomTextMesh.SetText(/* … */);
        goto B122;

    B46:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B55;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        if (x8 == 0) goto B136;
        if (w9 == 0) goto B137;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B138;
        UI.CustomTextMesh.SetText(/* … */);
        goto B122;

    B55:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B69;
        if (x8 == 0) goto B140;
        if (w9 == 0) goto B141;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B142;
        System.String.Format(/* … */);
        if (x19 == 0) goto B143;
        UI.CustomTextMesh.SetText(/* … */);
        if (x21 == 0) goto B139;
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();

    B67:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B139;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        goto B122;

    B69:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B85;
        if (x8 == 0) goto B144;
        if (w9 == 0) goto B145;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B146;
        if ((w8 & (1UL << 0)) != 0) goto B77;
        UnresolvedCall();

    B77:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B80;
        // cmp x9, x8
        if (ArmCondition.NE) goto B80;
        Extensions.RectTransformExtensions.Stretch(/* … */);

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();

    B82:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B148;
        CallIndirect(x9);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B149;
        UI.CustomTextMesh.SetText(/* … */);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        goto B122;

    B85:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B96;
        if (x8 == 0) goto B150;
        if (w9 == 0) goto B151;
        if (w8 != 0) goto B90;
        UnresolvedCall();

    B90:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B147;
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        UnresolvedCall();

    B93:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x22 == 0) goto B147;
        CallIndirect(x9);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B152;
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        goto B122;

    B96:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B102;
        if (x8 == 0) goto B153;
        if (w9 == 0) goto B154;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B155;
        UIPartsThumbnail.Stretch(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B156;
        UI.CustomTextMesh.SetText(/* … */);
        goto B122;

    B102:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B111;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B157;
        MasterDataManager.GetMasterBondReward(/* … */);
        if (w8 != 0) goto B106;
        UnresolvedCall();

    B106:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        AssetBundleNames.GetInGameVoiceFileName(/* … */);
        if (x8 == 0) goto B158;
        if (w9 == 0) goto B159;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x20 == 0) goto B160;
        if (x0 == 0) goto B161;
        UI.CustomTextMesh.SetText(/* … */);
        goto B122;

    B111:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B117;
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x20 == 0) goto B162;
        PlayerFrameModel.GetThumbnailAssetBundleName(/* … */);
        PlayerFrameModel.GetThumbnailAssetName(/* … */);
        if (x8 == 0) goto B166;
        if (w9 == 0) goto B167;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        _ = PlayerFrameModel.FrameName;
        if (x19 == 0) goto B169;
        UI.CustomTextMesh.SetText(/* … */);
        goto B122;

    B117:
        if (x8 == 0) goto B163;
        if (w9 == 0) goto B164;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B165;
        UIPartsThumbnail.Stretch(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B168;
        UI.CustomTextMesh.SetText(/* … */);

    B122:
        return;

    B123:
        UnresolvedCall();
        goto B259;

    B124:
        UnresolvedCall();
        goto B259;

    B125:
        UnresolvedCall();
        goto B259;

    B126:
        UnresolvedCall();
        goto B259;

    B127:
        UnresolvedCall();
        goto B259;

    B128:
        UnresolvedCall();
        goto B259;

    B129:
        UnresolvedCall();
        goto B259;

    B130:
        UnresolvedCall();
        goto B259;

    B131:
        UnresolvedCall();
        goto B259;

    B132:
        UnresolvedCall();
        goto B259;

    B133:
        UnresolvedCall();
        goto B259;

    B134:
        UnresolvedCall();
        goto B259;

    B135:
        UnresolvedCall();
        goto B259;

    B136:
        UnresolvedCall();
        goto B259;

    B137:
        UnresolvedCall();
        goto B259;

    B138:
        UnresolvedCall();
        goto B259;

    B139:
        UnresolvedCall();
        goto B259;

    B140:
        UnresolvedCall();
        goto B259;

    B141:
        UnresolvedCall();
        goto B259;

    B142:
        UnresolvedCall();
        goto B259;

    B143:
        UnresolvedCall();
        goto B259;

    B144:
        UnresolvedCall();
        goto B259;

    B145:
        UnresolvedCall();
        goto B259;

    B146:
        UnresolvedCall();
        goto B259;

    B147:
        UnresolvedCall();
        goto B259;

    B148:
        UnresolvedCall();
        goto B259;

    B149:
        UnresolvedCall();
        goto B259;

    B150:
        UnresolvedCall();
        goto B259;

    B151:
        UnresolvedCall();
        goto B259;

    B152:
        UnresolvedCall();
        goto B259;

    B153:
        UnresolvedCall();
        goto B259;

    B154:
        UnresolvedCall();
        goto B259;

    B155:
        UnresolvedCall();
        goto B259;

    B156:
        UnresolvedCall();
        goto B259;

    B157:
        UnresolvedCall();
        goto B259;

    B158:
        UnresolvedCall();
        goto B259;

    B159:
        UnresolvedCall();
        goto B259;

    B160:
        UnresolvedCall();
        goto B259;

    B161:
        UnresolvedCall();
        goto B259;

    B162:
        UnresolvedCall();
        goto B259;

    B163:
        UnresolvedCall();
        goto B259;

    B164:
        UnresolvedCall();
        goto B259;

    B165:
        UnresolvedCall();
        goto B259;

    B166:
        UnresolvedCall();
        goto B259;

    B167:
        UnresolvedCall();
        goto B259;

    B168:
        UnresolvedCall();
        goto B259;

    B169:
        UnresolvedCall();
        goto B259;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;
        goto B242;

    B242:
        goto B252;
        goto B248;
        goto B248;
        goto B248;
        goto B248;
        goto B248;

    B248:
        // cmp w21, #1
        if (ArmCondition.NE) goto B251;
        UnresolvedCall();
        UnresolvedCall();
        goto B262;

    B251:
        UnresolvedCall();

    B252:
        // cmp w21, #1
        if (ArmCondition.NE) goto B261;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B258;
        UnresolvedCall();
        if (x19 == 0) goto B260;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B257;
        UnresolvedCall();

    B257:
        CP.LogUtility.LogError(/* … */);
        goto B122;

    B258:
        UnresolvedCall();
        UnresolvedCall();

    B259:

    B260:
        UnresolvedCall();
        UnresolvedCall();

    B261:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<ChangeLiveCostumeColorCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<ChangeLiveCostumeColorCell> value)
    {
        TailCall(Unresolved);
    }

}
