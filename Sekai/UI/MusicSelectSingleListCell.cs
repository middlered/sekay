// Sekai.UI.MusicSelectSingleListCell
namespace Sekai.UI;

class MusicSelectSingleListCell
{
    public MusicSelectSingleListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void ChangeHighlightDisplay(MusicDifficulty difficultyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B119;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (x8 == 0) goto B100;
        if (x0 == 0) goto B120;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B162;
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        if (x0 == 0) goto B121;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B122;
        TMPro.TMP_Text.set_fontSize(/* … */);
        if (x8 == 0) goto B123;
        if (x0 == 0) goto B15;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B160;
        _ = MasterMusicModel.Title;
        if (x21 == 0) goto B161;
        CallIndirect(x9);

    B15:
        if (x0 == 0) goto B124;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B163;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        if (x0 == 0) goto B125;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B126;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x21 == 0) goto B127;
        CallIndirect(x9);
        if (x0 == 0) goto B128;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B129;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B164;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B165;
        UnityEngine.GameObject.SetActive(/* … */);

    B30:
        if (x8 == 0) goto B130;
        if (x0 == 0) goto B131;
        CallIndirect(x9);
        if (x0 == 0) goto B132;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B133;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B38;
        if (x0 == 0) goto B166;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B167;
        UnityEngine.GameObject.SetActive(/* … */);

    B38:
        if (x8 == 0) goto B134;
        if (x0 == 0) goto B135;
        CallIndirect(x9);
        if (x0 == 0) goto B136;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B137;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x0 == 0) goto B168;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B169;
        UnityEngine.GameObject.SetActive(/* … */);

    B46:
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B139;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (x0 == 0) goto B170;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B171;
        UnityEngine.GameObject.SetActive(/* … */);

    B52:
        if (x0 == 0) goto B140;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B141;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B142;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B143;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B144;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B145;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B146;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B147;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B148;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B149;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UI.MusicSelectSingleListCell.SetHighlightMvLabel(/* … */);
        if (x0 == 0) goto B150;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B151;
        CallIndirect(x9);
        if (x0 == 0) goto B152;
        CallIndirect(x9);
        if (x8 == 0) goto B73;

    B263:
        // cmp w22, w9
        if (ArmCondition.GE) goto B74;
        if (x0 == 0) goto B115;
        CallIndirect(x9);
        if (x8 == 0) goto B113;
        // cmp w22, w9
        if (ArmCondition.HS) goto B116;
        if (x0 == 0) goto B114;
        CallIndirect(x9);
        if (x8 != 0) goto B263;

    B73:
        UnresolvedCall();
        goto B271;

    B74:
        if (x0 == 0) goto B153;
        _ = TMPro.TMP_Text.rectTransform;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B154;
        _ = TMPro.TMP_Text.rectTransform;
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B155;
        _ = UnityEngine.UI.Graphic.rectTransform;
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B118;
        UI.UIPartsMarqueeGroup.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B118;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B84;
        if (x0 == 0) goto B118;
        UnityEngine.GameObject.SetActive(/* … */);

    B84:
        if (x0 == 0) goto B156;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B157;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B158;
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;

    B89:
        if (x0 == 0) goto B117;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B89;

    B91:
        if (x0 == 0) goto B159;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UI.MusicSelectSingleListCell.UpdateTextColor(/* … */);

    B266:
        return;

    B100:
        if (x8 == 0) goto B103;
        if ((w8 & (1UL << 0)) == 0) goto B104;
        goto B105;

    B103:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B105;

    B104:
        UnresolvedCall();

    B105:
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        if ((w8 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();

    B109:
        if (w8 != 0) goto B111;
        UnresolvedCall();

    B111:
        CP.LogUtility.LogError(/* … */);
        goto B266;

    B113:
        UnresolvedCall();
        goto B271;

    B114:
        UnresolvedCall();
        goto B271;

    B115:
        UnresolvedCall();
        goto B271;

    B116:
        UnresolvedCall();
        goto B271;

    B117:
        UnresolvedCall();
        goto B271;

    B118:
        UnresolvedCall();
        goto B271;

    B119:
        UnresolvedCall();
        goto B271;

    B120:
        UnresolvedCall();
        goto B271;

    B121:
        UnresolvedCall();
        goto B271;

    B122:
        UnresolvedCall();
        goto B271;

    B123:
        UnresolvedCall();
        goto B271;

    B124:
        UnresolvedCall();
        goto B271;

    B125:
        UnresolvedCall();
        goto B271;

    B126:
        UnresolvedCall();
        goto B271;

    B127:
        UnresolvedCall();
        goto B271;

    B128:
        UnresolvedCall();
        goto B271;

    B129:
        UnresolvedCall();
        goto B271;

    B130:
        UnresolvedCall();
        goto B271;

    B131:
        UnresolvedCall();
        goto B271;

    B132:
        UnresolvedCall();
        goto B271;

    B133:
        UnresolvedCall();
        goto B271;

    B134:
        UnresolvedCall();
        goto B271;

    B135:
        UnresolvedCall();
        goto B271;

    B136:
        UnresolvedCall();
        goto B271;

    B137:
        UnresolvedCall();
        goto B271;

    B138:
        UnresolvedCall();
        goto B271;

    B139:
        UnresolvedCall();
        goto B271;

    B140:
        UnresolvedCall();
        goto B271;

    B141:
        UnresolvedCall();
        goto B271;

    B142:
        UnresolvedCall();
        goto B271;

    B143:
        UnresolvedCall();
        goto B271;

    B144:
        UnresolvedCall();
        goto B271;

    B145:
        UnresolvedCall();
        goto B271;

    B146:
        UnresolvedCall();
        goto B271;

    B147:
        UnresolvedCall();
        goto B271;

    B148:
        UnresolvedCall();
        goto B271;

    B149:
        UnresolvedCall();
        goto B271;

    B150:
        UnresolvedCall();
        goto B271;

    B151:
        UnresolvedCall();
        goto B271;

    B152:
        UnresolvedCall();
        goto B271;

    B153:
        UnresolvedCall();
        goto B271;

    B154:
        UnresolvedCall();
        goto B271;

    B155:
        UnresolvedCall();
        goto B271;

    B156:
        UnresolvedCall();
        goto B271;

    B157:
        UnresolvedCall();
        goto B271;

    B158:
        UnresolvedCall();
        goto B271;

    B159:
        UnresolvedCall();
        goto B271;

    B160:
        UnresolvedCall();
        goto B271;

    B161:
        UnresolvedCall();
        goto B271;

    B162:
        UnresolvedCall();
        goto B271;

    B163:
        UnresolvedCall();
        goto B271;

    B164:
        UnresolvedCall();
        goto B271;

    B165:
        UnresolvedCall();
        goto B271;

    B166:
        UnresolvedCall();
        goto B271;

    B167:
        UnresolvedCall();
        goto B271;

    B168:
        UnresolvedCall();
        goto B271;

    B169:
        UnresolvedCall();
        goto B271;

    B170:
        UnresolvedCall();
        goto B271;

    B171:
        UnresolvedCall();
        goto B271;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;
        goto B267;

    B267:
        // cmp w1, #1
        if (ArmCondition.NE) goto B270;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B259;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B269;
        UnresolvedCall();

    B269:
        CP.LogUtility.LogException(/* … */);
        return;

    B270:
        UnresolvedCall();

    B259:
        UnresolvedCall();
        UnresolvedCall();

    B271:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeNotHighlightedDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        TMPro.TMP_Text.set_fontSize(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B63;
        _ = MasterMusicModel.Title;
        UITextUtility.UpdateFittingShowAreaText(/* … */);

    B12:
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B16:
        if (x0 == 0) goto B63;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B24;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B24:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B30;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B30:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B36;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B36:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B42;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B42:
        if (x0 == 0) goto B63;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        UI.MusicSelectSingleListCell.SetHighlightMvLabel(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        if (x8 == 0) goto B63;

    B57:
        // cmp w22, w9
        if (ArmCondition.GE) goto B64;
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        if (x8 == 0) goto B63;
        // cmp w22, w9
        if (ArmCondition.HS) goto B78;
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        if (x8 != 0) goto B57;

    B63:
        UnresolvedCall();

    B64:
        if (x0 == 0) goto B63;
        UI.UIPartsMarqueeGroup.set_EnableMarquee(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B69;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B69:
        if (x0 == 0) goto B63;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B63;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;

    B74:
        if (x0 == 0) goto B63;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B74;

    B76:
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.MusicSelectSingleListCell.UpdateTextColor(/* … */);
        return;

    B78:
        UnresolvedCall();
    }

    private MusicClearStatus GetClearStatusWithCustomScore(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w8, #0
        // ccmp x0, #0, #4, ne
        if (ArmCondition.NE) goto B6;

    B4:
        if (x0 == 0) goto B7;
        MusicViewDataBase.GetClearStatus(/* … */);
        return Result();

    B6:
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        TailCall(Sekai.UI.MusicSelectSingleListCell.ChangeNotHighlightedDisplay);
    }

    public void LoadJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        MusicUtility.GetJacketResourceInfo(/* … */);
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B7:
        if (w8 == 0) goto B12;

    B8:
        if (x21 == 0) goto B13;

    B9:
        TailJumpIndirect(x7);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B13:
        UnresolvedCall();
    }

    public void OnClickSelectedCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void SetClearStatusImage(CustomImage image, bool existsDifficulty, MusicClearStatus clearStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w22
        if (ArmCondition.EQ) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);

    B7:
        if (w22 == 0) goto B13;
        if (ArmCondition.MI) goto B14;
        if (x9 == 0) goto B29;
        // cmp w8, w10
        if (ArmCondition.GE) goto B14;
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;

    B13:
        return;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B29;
        _ = MasterMusicModel.Id;
        UnresolvedCall();
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B20:
        if (w8 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B23:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B30;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B28:
        TailCall(UnityEngine.UI.Image.set_sprite);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetHighlightMvLabel(bool isHighlight)
    {
        if (w1 == 0) goto B11;
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B11:
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B21;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B21:
        UnresolvedCall();
    }

    public virtual void Setup(MusicViewDataBase data, MusicDifficulty difficultyType, Dictionary<MusicDifficulty, UserCustomMusicScorePublishedResponse> selectedCustomScores)
    {
        if ((w8 & (1UL << 0)) != 0) goto B197;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B197:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B14;
        UI.MusicSelectSingleListCell.LoadJacket(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B116;
        _ = MasterMusicModel.Title;
        UITextUtility.UpdateFittingShowAreaText(/* … */);

    B23:
        if (x0 == 0) goto B81;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B82;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B112;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B113;
        UnityEngine.GameObject.SetActive(/* … */);

    B29:
        if (x0 == 0) goto B83;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B192;
        if (x0 == 0) goto B114;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B115;
        UnityEngine.GameObject.SetActive(/* … */);

    B192:
        if (x21 == 0) goto B85;
        // cmp w8, #1
        UI.MusicSelectSingleListCell.UpdatePlayLv(/* … */);
        if (x0 == 0) goto B86;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B200;
        UnresolvedCall();

    B200:
        if (x0 == 0) goto B203;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x0, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B203;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        goto B205;

    B203:
        if (x0 == 0) goto B107;
        MusicViewDataBase.GetClearStatus(/* … */);

    B205:
        UI.MusicSelectSingleListCell.SetClearStatusImage(/* … */);
        if (x0 == 0) goto B87;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B208;
        UnresolvedCall();

    B208:
        if (x0 == 0) goto B211;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x0, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B211;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        goto B213;

    B211:
        if (x0 == 0) goto B108;
        MusicViewDataBase.GetClearStatus(/* … */);

    B213:
        UI.MusicSelectSingleListCell.SetClearStatusImage(/* … */);
        if (x0 == 0) goto B88;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B216;
        UnresolvedCall();

    B216:
        if (x0 == 0) goto B219;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x0, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B219;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        goto B221;

    B219:
        if (x0 == 0) goto B109;
        MusicViewDataBase.GetClearStatus(/* … */);

    B221:
        UI.MusicSelectSingleListCell.SetClearStatusImage(/* … */);
        if (x0 == 0) goto B89;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B224;
        UnresolvedCall();

    B224:
        if (x0 == 0) goto B227;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x0, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B227;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        goto B229;

    B227:
        if (x0 == 0) goto B110;
        MusicViewDataBase.GetClearStatus(/* … */);

    B229:
        UI.MusicSelectSingleListCell.SetClearStatusImage(/* … */);
        if (x0 == 0) goto B90;
        MusicViewDataBase.ExistsDifficulty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B232;
        UnresolvedCall();

    B232:
        if (x0 == 0) goto B235;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp x0, #0
        // cmp w8, #1
        if (ArmCondition.NE) goto B235;
        ApiData.UserCustomMusicScorePublishedResponse.GetClearStatus(/* … */);
        goto B237;

    B235:
        if (x0 == 0) goto B111;
        MusicViewDataBase.GetClearStatus(/* … */);

    B237:
        UI.MusicSelectSingleListCell.SetClearStatusImage(/* … */);
        if (x8 == 0) goto B91;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x8 == 0) goto B92;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x8 == 0) goto B93;
        MusicUtility.HasMusicCategoryOf(/* … */);
        if (x0 == 0) goto B94;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B95;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B96;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B97;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B98;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B99;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B100;
        MusicViewDataBase.IsReleased(/* … */);
        if (x0 == 0) goto B101;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B102;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;

    B63:
        if (x0 == 0) goto B79;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B63;

    B65:
        if (x0 == 0) goto B104;
        UnityEngine.GameObject.SetActive(/* … */);
        UI.MusicSelectSingleListCell.UpdateTextColor(/* … */);
        if (x0 == 0) goto B105;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B106;
        UnityEngine.GameObject.SetActive(/* … */);

    B239:
        return;

    B14:
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B70;
        goto B71;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B71;

    B70:
        UnresolvedCall();

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        if (w8 != 0) goto B240;
        UnresolvedCall();

    B240:
        CP.LogUtility.LogError(/* … */);
        goto B239;

    B79:
        UnresolvedCall();
        goto B186;

    B80:
        UnresolvedCall();
        goto B186;

    B81:
        UnresolvedCall();
        goto B186;

    B82:
        UnresolvedCall();
        goto B186;

    B83:
        UnresolvedCall();
        goto B186;

    B84:
        UnresolvedCall();
        goto B186;

    B85:
        UnresolvedCall();
        goto B186;

    B86:
        UnresolvedCall();
        goto B186;

    B87:
        UnresolvedCall();
        goto B186;

    B88:
        UnresolvedCall();
        goto B186;

    B89:
        UnresolvedCall();
        goto B186;

    B90:
        UnresolvedCall();
        goto B186;

    B91:
        UnresolvedCall();
        goto B186;

    B92:
        UnresolvedCall();
        goto B186;

    B93:
        UnresolvedCall();
        goto B186;

    B94:
        UnresolvedCall();
        goto B186;

    B95:
        UnresolvedCall();
        goto B186;

    B96:
        UnresolvedCall();
        goto B186;

    B97:
        UnresolvedCall();
        goto B186;

    B98:
        UnresolvedCall();
        goto B186;

    B99:
        UnresolvedCall();
        goto B186;

    B100:
        UnresolvedCall();
        goto B186;

    B101:
        UnresolvedCall();
        goto B186;

    B102:
        UnresolvedCall();
        goto B186;

    B103:
        UnresolvedCall();
        goto B186;

    B104:
        UnresolvedCall();
        goto B186;

    B105:
        UnresolvedCall();
        goto B186;

    B106:
        UnresolvedCall();
        goto B186;

    B107:
        UnresolvedCall();
        goto B186;

    B108:
        UnresolvedCall();
        goto B186;

    B109:
        UnresolvedCall();
        goto B186;

    B110:
        UnresolvedCall();
        goto B186;

    B111:
        UnresolvedCall();
        goto B186;

    B112:
        UnresolvedCall();
        goto B186;

    B113:
        UnresolvedCall();
        goto B186;

    B114:
        UnresolvedCall();
        goto B186;

    B115:
        UnresolvedCall();
        goto B186;

    B116:
        UnresolvedCall();
        goto B186;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;
        goto B180;

    B180:
        // cmp w1, #1
        if (ArmCondition.NE) goto B187;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B185;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B241;
        UnresolvedCall();

    B241:
        CP.LogUtility.LogException(/* … */);
        return;

    B185:
        UnresolvedCall();
        UnresolvedCall();

    B186:
        UnresolvedCall();

    B187:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupSekaiCupObj()
    {
        if (x0 == 0) goto B3;
        _ = MusicViewDataBase.MusicId;
        PreliminaryTournamentUtility.IsSpecifiedMusic(/* … */);
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void UpdatePlayLv(MusicDifficulty difficultyType, bool showRange)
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

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x22 == 0) goto B14;
        CallIndirect(x9);
        if (w21 == 0) goto B32;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x8 == 0) goto B14;

    B11:
        // cmp x21, x9
        if (ArmCondition.GE) goto B37;
        if (x0 == 0) goto B14;
        MusicViewDataBase.GetPlayLevel(/* … */);
        // cmp w0, w25
        // cmp w0, w24
        if (x8 != 0) goto B11;

    B14:
        UnresolvedCall();

    B15:
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B17:
        if (w8 == 0) goto B45;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        goto B89;

    B23:
        if (x8 == 0) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B67;

    B25:
        if (w8 == 0) goto B68;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:

    B89:
        TailCall(CP.LogUtility.LogError);

    B32:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        MusicViewDataBase.GetPlayLevel(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B70;
        System.Int32.ToString(/* … */);
        if (x19 != 0) goto B42;
        goto B14;

    B37:
        if ((w25 & (1UL << 31)) != 0) goto B47;
        if ((w24 & (1UL << 31)) != 0) goto B47;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B14;

    B42:
        goto B83;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B47:
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B52:
        if (w8 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B55:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B58;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B58:
        // cmp w8, #2
        if (ArmCondition.LS) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B61;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B61:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B84;
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B82;
        goto B14;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B70:
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterMusicAllModel.Id;
        UnresolvedCall();
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B75;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B75:
        if (w8 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B78;
        UnresolvedCall();
        if (x0 == 0) goto B85;

    B78:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B84;
        UnresolvedCall();
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B14;

    B82:

    B83:
        CallIndirect(x9);
        return;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateTextColor(bool isHighlight, bool isReleased)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        goto B21;

    B8:
        if (w21 == 0) goto B14;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        goto B21;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;

    B21:
        TailJumpIndirect(x2);

    B20:
        UnresolvedCall();
    }

    private void UpdateTitleFittingShowArea()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = MasterMusicAllModel.Music;
        if (x0 == 0) goto B5;
        _ = MasterMusicModel.Title;
        TailCall(Sekai.UITextUtility.UpdateFittingShowAreaText);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public bool get_EnableSelfButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public float get_HighlightSizeX()
    {
        return Result();
    }

    public float get_HighlightSizeY()
    {
        return Result();
    }

    public bool get_IsShowAprilFool()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public MusicViewDataBase get_ViewData()
    {
        return Result();
    }

    public bool get_VisibleUnderLine()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public void set_EnableSelfButton(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    public void set_IsShowAprilFool(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_VisibleUnderLine(bool value)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
