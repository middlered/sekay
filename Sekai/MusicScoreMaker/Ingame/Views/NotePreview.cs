// Sekai.MusicScoreMaker.Ingame.Views.NotePreview
namespace Sekai.MusicScoreMaker.Ingame.Views;

class NotePreview
{
    static NotePreview()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public NotePreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool ContainsScreenPoint(Vector2 screenPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.canvas;
        if (w9 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B12:
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.canvas;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Canvas.worldCamera;

    B15:
        if (x0 == 0) goto B19;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(UnityEngine.RectTransformUtility.RectangleContainsScreenPoint);

    B19:
        UnresolvedCall();
    }

    private void DestroyMaterials()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w9, #0
        if (ArmCondition.LE) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w9, #0
        if (ArmCondition.GT) goto B3;

    B6:
        if (w9 == 0) goto B17;
        if (w8 == 0) goto B18;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B9:
        if (w8 == 0) goto B22;

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B12:
        if (w8 == 0) goto B27;

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B15:
        if (w8 == 0) goto B32;

    B16:
        UnresolvedCall();
        return;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B19:
        if (w8 == 0) goto B33;
        if (w8 == 0) goto B34;

    B21:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B22:
        UnresolvedCall();
        goto B10;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B24:
        if (w8 == 0) goto B35;
        if (w8 == 0) goto B36;

    B26:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B27:
        UnresolvedCall();
        goto B13;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B29:
        if (w8 == 0) goto B37;
        if (w8 == 0) goto B38;

    B31:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B32:
        UnresolvedCall();
        goto B16;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B34:
        UnresolvedCall();
        goto B21;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B36:
        UnresolvedCall();
        goto B26;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B38:
        UnresolvedCall();
        goto B31;
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllListeners(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NotePreview.DestroyMaterials);

    B2:
        UnresolvedCall();
    }

    private void InitializeMaterials()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w9, #1
        if (ArmCondition.LE) goto B6;
        goto B63;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.GT) goto B63;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B25;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B10:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (w9 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B25;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B15:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B64;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B25;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B64;
        UnityEngine.Material.GetColor(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.Material.SetColor(/* … */);

    B25:
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B44;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B29:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (w9 == 0) goto B33;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B44;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B34:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B64;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B44;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B64;
        UnityEngine.Material.GetColor(/* … */);
        if (x0 == 0) goto B64;
        UnityEngine.Material.SetColor(/* … */);

    B44:
        if (w9 == 0) goto B47;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B48;
        goto B63;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;

    B48:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (w9 == 0) goto B52;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B53;
        goto B63;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;

    B53:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B64;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B63;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x0 == 0) goto B64;
        UnityEngine.Material.GetColor(/* … */);
        if (x0 == 0) goto B64;
        TailCall(UnityEngine.Material.SetColor);

    B63:
        return;

    B64:
        UnresolvedCall();
    }

    private void OnClick(PointerEventData pointerEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnNotePreviewClickEvent>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private void OnDrag(PointerEventData pointerEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;

    B4:
        return;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnNotePreviewDragEvent>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B8:
        UnresolvedCall();
    }

    private void OnPointerDown(PointerEventData pointerEventData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B3;

    B3:
        return;
    }

    private void OnPointerUp(PointerEventData pointerEventData, bool isLongPress, bool isDragging)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B7;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnNotePreviewPointerUpEvent>(/* … */);
        if (x23 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Release()
    {
        // cmp w8, w9
        if (ArmCondition.EQ) goto B5;
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void SetArrowImage(NoteType noteType, NoteCategory noteCategory, NoteDirection noteDirection)
    {
        if (x9 == 0) goto B16;
        // cmp w2, #8
        if (ArmCondition.EQ) goto B3;
        // cmp w2, #3
        if (ArmCondition.NE) goto B7;

    B3:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        // cmp w11, w1
        // ccmp w10, w3, #0, eq
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp w20, #1
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    private void SetConnectionImage(NoteType noteType, NoteCategory noteCategory)
    {
        if (x8 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.LT) goto B5;

    B3:
        // cmp w10, w1
        // ccmp w11, w2, #0, eq
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B3;

    B5:
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B11:
        UnresolvedCall();
    }

    public void SetHideNoInGameSprite(bool hide)
    {
        return;
    }

    public void SetImage(NoteType noteType, NoteCategory noteCategory, NoteDirection noteDirection, bool isSkip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B5;
        if (x0 == 0) goto B49;
        goto B23;

    B5:
        if (x0 == 0) goto B49;
        UI.CustomImage.SetActive(/* … */);
        if (x8 == 0) goto B49;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B9:
        // cmp w10, w21
        // ccmp w11, w20, #0, eq
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        if (x0 == 0) goto B49;
        // cmp w20, #0
        UI.CustomImage.SetActive(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B24;
        return;

    B14:
        if (x0 == 0) goto B49;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B49;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (x20 == 0) goto B49;
        if (x0 == 0) goto B49;

    B23:
        TailCall(Sekai.UI.CustomImage.SetActive);

    B24:
        if (x0 == 0) goto B49;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 == 0) goto B49;
        if (w9 == 0) goto B38;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B39;

    B28:
        if (w8 == 0) goto B43;

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;

    B30:
        if (w8 != 0) goto B47;
        UnresolvedCall();
        goto B47;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B33:
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Sprite.rect;
        if (x0 == 0) goto B49;
        _ = UnityEngine.UI.Image.pixelsPerUnit;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B39:
        if (x8 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Sprite.rect;
        if (x0 == 0) goto B49;
        _ = UnityEngine.UI.Image.pixelsPerUnit;
        if (w8 != 0) goto B29;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B44:
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B46:
        UnresolvedCall();

    B47:
        if (x20 == 0) goto B49;
        return;

    B49:
        UnresolvedCall();
    }

    public void SetInteractive(bool isInteractive)
    {
        return;
    }

    public void SetNoteScaleMultiplier(float multiplier)
    {
        return;
    }

    private void SetRect(float centerX, float showY, float width)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B36;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.MI) goto B7;

    B7:
        // fcmp s0, s8
        if (ArmCondition.EQ) goto B30;
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B21;
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B36;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B36;
        goto B29;

    B21:
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B36;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B30;
        if (x0 == 0) goto B36;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B36;

    B29:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateNoteYScale(/* … */);
        // fcmp s1, s2
        if (ArmCondition.EQ) goto B35;
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.Transform.set_localScale);

    B35:
        return;

    B36:
        UnresolvedCall();
    }

    public void Setup()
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
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnClickEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnDragEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerDownEvent>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Input.ToolInputHandler.OnPointerUpEvent>(/* … */);
        if (x20 == 0) goto B4;
        MusicScoreMaker.Ingame.Input.ToolInputHandler.RemoveAllAndAddListener(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.InitializeMaterials(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.NotePreview.Release);

    B4:
        UnresolvedCall();
    }

    public void Show(MusicScoreNoteBase noteBase, long startTicks, long endTicks, MusicScoreMakerData MusicScoreMakerData, RectTransform parentRectTransform, float currentMusicScoreScale = 1, in Nullable<ParentRectContext> parentRectContext)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B32;
        if (x23 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        // cmp w8, w1
        if (ArmCondition.NE) goto B12;
        // cmp w9, w10
        if (ArmCondition.NE) goto B11;
        // cmp w9, w10
        if (ArmCondition.NE) goto B11;
        // cmp w9, w10
        if (ArmCondition.NE) goto B12;
        goto B13;

    B10:
        goto B12;

    B11:

    B12:
        MusicScoreMaker.Ingame.Views.NotePreview.SetImage(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.SetArrowImage(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.SetConnectionImage(/* … */);

    B13:
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        // cmp w8, w0
        if (ArmCondition.EQ) goto B16;
        MusicScoreMaker.Ingame.Views.NotePreview.UpdateNoteColor(/* … */);

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindPrevNote(/* … */);
        MusicScoreMaker.Ingame.Models.MusicScoreNoteBase.FindNextNote(/* … */);
        if (x25 == 0) goto B29;
        if (x0 == 0) goto B29;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLane(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.UpdateRect(/* … */);
        goto B25;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNoteOperation(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.UpdateRect(/* … */);

    B25:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        goto B31;

    B29:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;

    B31:
        UnityEngine.GameObject.SetActive(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private void UpdateNoteColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B6:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        // cmp w20, #0
        CallIndirect(x9);
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B11:
        if (w9 == 0) goto B18;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B24;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B16:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (w9 != 0) goto B12;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B19:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        // cmp w20, #0
        CallIndirect(x9);
        if (w8 == 0) goto B27;
        if (w8 == 0) goto B28;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B24:
        if (w9 == 0) goto B31;

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;
        goto B41;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B29:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (w9 != 0) goto B25;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B32:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        // cmp w20, #0
        CallIndirect(x9);
        if (w8 == 0) goto B39;
        if (w8 == 0) goto B40;

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B37:
        if (x0 == 0) goto B42;
        TailJumpIndirect(x3);

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B37;

    B41:
        return;

    B42:
        UnresolvedCall();
    }

    private void UpdateRect(long ticks, long startTicks, long endTicks, float laneStart, float laneEnd, in Nullable<ParentRectContext> parentRectContext)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.SetRect(/* … */);
        return;

    B8:
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B7;
        goto B6;

    B12:
        UnresolvedCall();
    }

    private void UpdateRect(long ticks, long startTicks, long endTicks, int laneStart, int laneEnd, in Nullable<ParentRectContext> parentRectContext)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewCenterXAndWidth(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcPreviewPositionYFromTicks(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.SetRect(/* … */);
        return;

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B13:
        UnresolvedCall();
    }

    public void UpdateSelectedIndicator(MusicScoreNoteBase noteBase, MusicScoreMakerData MusicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x21 == 0) goto B6;
        _ = MusicScoreMaker.Ingame.Models.MusicScoreMakerData.SelectedNoteTargetIdSet;
        if (x0 == 0) goto B7;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        MusicScoreMaker.Ingame.Views.NotePreview.UpdateNoteColor(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public bool get_IsUsing()
    {
        // cmp w8, w9
        return Result();
    }

    public int get_NoteId()
    {
        return Result();
    }

    public RectTransform get_RectTransform()
    {
        return Result();
    }

    public long get_Tick()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void set_NoteId(int value)
    {
        return;
    }

}
