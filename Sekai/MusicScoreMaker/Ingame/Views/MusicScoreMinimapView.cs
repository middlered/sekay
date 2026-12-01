// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMinimapView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMinimapView
{
    static MusicScoreMinimapView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SetFocusTicksEvent>(/* … */);
        TailCall(Unresolved);
    }

    public MusicScoreMinimapView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private static float ApplyEasing(float t, NoteLineType lineType)
    {
        // cmp w0, #2
        // cmp w0, #1
        return Result();
    }

    private static int CalculateTextureHeight(long rangeTicks)
    {
        // cmp w8, #0x40
        // cmp w8, #1, lsl #12
        return Result();
    }

    private void ClearPixelBuffer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;

    B4:
        // cmp x20, w8, sxtw
        if (ArmCondition.GE) goto B10;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp x20, x8
        if (ArmCondition.HS) goto B11;
        if (x21 != 0) goto B4;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private static long ComputeDataFingerprint(MusicScoreMakerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x21 == 0) goto B11;
        // cmp w23, #1
        if (ArmCondition.LT) goto B8;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        // cmp w23, w22
        if (ArmCondition.NE) goto B6;

    B8:
        if (x8 == 0) goto B10;

    B9:

    B10:
        return Result();

    B11:
        if (x8 != 0) goto B9;
        goto B10;

    B13:
        UnresolvedCall();
    }

    private void CreateOrResizeTexture(int textureHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Destroy(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x22 == 0) goto B11;
        UnityEngine.Texture.set_filterMode(/* … */);
        UnityEngine.Texture.set_wrapMode(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    private void CreateViewportFrame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B18;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_type(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B30;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B5:
        if (w9 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B7:
        if (w9 == 0) goto B20;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B9:
        if (w9 == 0) goto B24;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B29;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (x0 == 0) goto B30;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (w9 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B8;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B10;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B25:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B29:
        TailCall(Unresolved);

    B30:
        UnresolvedCall();
    }

    private void DrawBarLines(List<MusicScoreEventData> eventList, int textureHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B7;

    B5:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeSignatureFromChangeValue(/* … */);

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B12;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B6;
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.DrawBarLinesInRange(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B11:

    B12:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.DrawBarLinesInRange(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void DrawBarLinesInRange(long startTicks, long endTicks, int numerator, int denominator, int textureHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w23, #1
        if (ArmCondition.LT) goto B7;
        // cmp x23, #1
        if (ArmCondition.LT) goto B7;
        if (ArmCondition.LE) goto B6;

    B6:
        // cmp x21, x8
        if (ArmCondition.LE) goto B8;

    B7:
        return;

    B8:
        goto B10;

    B9:
        // cmp x21, x8
        if (ArmCondition.GT) goto B7;

    B10:
        // cmp x21, x8
        if (ArmCondition.GT) goto B7;
        if (ArmCondition.LT) goto B9;
        // cmp x9, #1
        if (ArmCondition.LT) goto B15;
        if ((w8 & (1UL << 31)) == 0) goto B16;
        goto B9;

    B15:
        if ((w8 & (1UL << 31)) != 0) goto B9;

    B16:
        // cmp w8, w9
        if (ArmCondition.GE) goto B9;
        goto B19;

    B18:
        if (ArmCondition.EQ) goto B9;

    B19:
        if (x20 == 0) goto B27;
        // cmp x27, x8
        if (ArmCondition.HS) goto B26;
        if (w9 != 0) goto B18;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp x27, x8
        if (ArmCondition.HS) goto B26;
        goto B18;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void DrawLongNoteBand(MusicScoreNoteBase note, Dictionary<int, MusicScoreNoteBase> noteIdCache, int textureHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B37;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B23;
        if (x22 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B23;
        // cmp x8, x10
        if (ArmCondition.GE) goto B9;
        if (x9 == 0) goto B37;
        // cmp x11, x10
        if (ArmCondition.LT) goto B23;

    B9:
        // cmp x8, x10
        if (ArmCondition.LE) goto B13;
        if (x9 == 0) goto B37;
        // cmp x11, x10
        if (ArmCondition.LE) goto B14;
        goto B23;

    B13:
        if (x9 == 0) goto B37;

    B14:
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #1
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp x9, #1
        if (ArmCondition.LT) goto B20;
        if (x8 == 0) goto B37;
        goto B22;

    B20:
        if (x8 == 0) goto B37;

    B22:
        // cmp w10, w9
        // cmp w11, w19
        // cmp w24, w25
        if (ArmCondition.LE) goto B24;

    B23:
        return;

    B24:
        goto B26;

    B25:
        // cmp w24, w25
        if (ArmCondition.GT) goto B23;

    B26:
        // cmp w19, #1
        if (ArmCondition.LT) goto B28;

    B28:
        // fcmp s0, #0.0
        // fcmp s0, s10
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        // cmp w26, #2
        // cmp w26, #1
        // cmp w8, #0x48
        // fcmp s1, s15
        // fcmp s0, s15
        // ccmp w8, w9, #4, ne
        if (ArmCondition.LE) goto B25;
        goto B33;

    B32:
        if (ArmCondition.EQ) goto B25;

    B33:
        if (x10 == 0) goto B37;
        // cmp w9, w11
        if (ArmCondition.HS) goto B38;
        if (w11 != 0) goto B32;
        goto B32;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    private void DrawNote(MusicScoreNoteBase note, int textureHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        // cmp w22, #0xf
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (ArmCondition.LT) goto B5;
        // cmp x9, x10
        if (ArmCondition.GT) goto B5;
        // cmp x9, #1
        if (ArmCondition.LT) goto B10;
        // cmp w8, w9
        // cmp w8, #0
        goto B11;

    B10:

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.GetNoteColor(/* … */);
        // cmp w9, #0x48
        // cmp w8, w9
        if (ArmCondition.GE) goto B5;
        if ((w24 & (1UL << 31)) != 0) goto B20;
        // cmp w24, w20
        if (ArmCondition.GE) goto B20;

    B17:
        if (x12 == 0) goto B27;
        // cmp w13, w14
        if (ArmCondition.HS) goto B28;
        // cmp x11, x9
        if (ArmCondition.LT) goto B17;

    B20:
        if (ArmCondition.MI) goto B5;
        // cmp w10, w20
        if (ArmCondition.GE) goto B5;

    B23:
        if (x11 == 0) goto B27;
        // cmp w12, w13
        if (ArmCondition.HS) goto B28;
        // cmp x8, x9
        if (ArmCondition.LT) goto B23;
        goto B5;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private static Color32 GetNoteColor(NoteCategory category, NoteType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #5
        if (ArmCondition.LE) goto B9;
        // cmp w20, #8
        if (ArmCondition.LE) goto B16;
        // cmp w8, #3
        if (ArmCondition.HS) goto B29;
        // cmp w19, #1
        if (ArmCondition.NE) goto B26;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        return Result();

    B9:
        // cmp w20, #2
        if (ArmCondition.GT) goto B21;
        // cmp w8, #2
        if (ArmCondition.LO) goto B17;
        if (w20 != 0) goto B40;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B41;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();

    B16:
        // cmp w8, #2
        if (ArmCondition.HS) goto B34;

    B17:
        // cmp w19, #1
        if (ArmCondition.NE) goto B23;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        return Result();

    B21:
        // cmp w8, #2
        if (ArmCondition.HS) goto B39;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B18;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        return Result();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        return Result();

    B29:
        // cmp w20, #0xc
        if (ArmCondition.NE) goto B40;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B41;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        return Result();

    B34:
        // cmp w20, #8
        if (ArmCondition.NE) goto B40;

    B35:
        // cmp w19, #1
        if (ArmCondition.NE) goto B44;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        return Result();

    B39:
        // cmp w20, #3
        if (ArmCondition.EQ) goto B35;

    B40:
        // cmp w19, #1
        if (ArmCondition.NE) goto B47;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        return Result();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        return Result();

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        return Result();
    }

    private void HandlePointerInput(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        // cmp x8, #1
        if (ArmCondition.LT) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x20 == 0) goto B20;
        _ = UnityEngine.EventSystems.PointerEventData.pressEventCamera;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (w0 == 0) goto B19;
        if (x21 == 0) goto B20;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, #0.0
        // fcmp s0, s1
        // fcmp s0, s1
        // cmp x8, x9
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.UpdateDisplayRange);

    B2:
        return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.HandlePointerInput);
    }

    private void OnMaxTicksCacheInvalidated(InvalidateMaxFocusableTicksCacheEvent evt)
    {
        return;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.HandlePointerInput);
    }

    private long PixelYToTicks(int pixelY, int textureHeight)
    {
        // cmp w2, #1
        if (ArmCondition.LT) goto B2;

    B2:
        return Result();
    }

    private bool RebuildTexture(MusicScoreMakerData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        // cmp x20, #1
        if (ArmCondition.LT) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #0x40
        // cmp w8, #1, lsl #12
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B15;

    B9:
        goto B34;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B11:
        // cmp w8, w20
        if (ArmCondition.NE) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        if (x22 != 0) goto B17;
        goto B23;

    B15:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.CreateOrResizeTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        if (x22 == 0) goto B23;

    B17:

    B18:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B24;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp x24, x8
        if (ArmCondition.HS) goto B35;
        if (x22 != 0) goto B18;

    B23:
        UnresolvedCall();

    B24:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.DrawBarLines(/* … */);
        if (x22 == 0) goto B31;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetNoteIdCacheOrRebuild(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B28;

    B27:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.DrawNote(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B31;

    B28:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B23;
        // cmn w8, #1
        if (ArmCondition.EQ) goto B27;
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.DrawLongNoteBand(/* … */);
        goto B27;

    B31:
        if (x0 == 0) goto B23;
        UnityEngine.Texture2D.SetPixels32(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Texture2D.Apply(/* … */);

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.CreateViewportFrame(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B13;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private int TicksToPixelY(long ticks, int textureHeight)
    {
        // cmp x8, #1
        if (ArmCondition.LT) goto B2;
        return Result();

    B2:
        return Result();
    }

    private void UpdateDisplayRange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetMusicScoreTicksMax(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetFocusTicks(/* … */);
        // cmp x20, #1
        if (ArmCondition.LT) goto B6;
        goto B7;

    B6:

    B7:
        // fcmp d0, d1
        if (ArmCondition.PL) goto B9;

    B9:
        // cmp x20, #1
        if (ArmCondition.LT) goto B12;
        // cmp x8, x20
        if (ArmCondition.LE) goto B12;
        // cmp x9, #0xe0

    B12:
        // cmp x20, #1
        // cmp x20, x9
        // cmp w8, w9
        if (ArmCondition.EQ) goto B14;

    B14:
        return;
    }

    public void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.UpdateDisplayRange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B19;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.ComputeDataFingerprint(/* … */);
        // cmp x0, x8
        if (ArmCondition.EQ) goto B11;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        if ((x8 & (1UL << 63)) != 0) goto B17;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B17;

    B15:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.RebuildTexture(/* … */);
        if (w0 == 0) goto B17;

    B17:
        MusicScoreMaker.Ingame.Views.MusicScoreMinimapView.UpdateViewportIndicator(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void UpdateViewportIndicator()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp x8, #1
        if (ArmCondition.LT) goto B3;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetCurrentMusicScoreStartTicks(/* … */);
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetShowTicksRange(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B30;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B13:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B18;
        // cmp x9, x8
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B30;

    B18:
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B20:
        if (x0 == 0) goto B36;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x22 == 0) goto B36;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        if (x8 == 0) goto B36;
        if (w9 == 0) goto B37;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B37;
        if (x9 == 0) goto B36;
        if (w10 == 0) goto B37;
        // cmp w10, #1
        if (ArmCondition.EQ) goto B37;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B30;
        // fcmp s2, #0.0
        // fcmp s1, #0.0
        // fcmp s2, s3
        // fcmp s0, s3
        goto B31;

    B30:

    B31:
        // fcmp s0, #0.0
        // fcmp s1, s0
        // fcmp s0, s8
        if (ArmCondition.NE) goto B33;
        // fcmp s0, s9
        if (ArmCondition.EQ) goto B3;

    B33:
        if (x0 == 0) goto B36;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

}
