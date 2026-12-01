// Sekai.NoteLineView
namespace Sekai;

class NoteLineView
{
    static NoteLineView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public NoteLineView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Add(GuideNote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void Add(LongNote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void CalculateTrapezoidVertex(NoteLineView.Setting startSetting, NoteLineView.Setting endSetting)
    {
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B20;
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B21;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B21;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B21;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        if (x8 == 0) goto B21;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (w0 == 0) goto B38;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B6:
        if (w8 == 0) goto B14;

    B9:
        // cmp w9, #1
        if (ArmCondition.GE) goto B15;
        goto B23;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.LT) goto B23;

    B15:
        if (x10 == 0) goto B33;
        // cmp x11, x10
        // cmp x11, #8
        if (ArmCondition.HS) goto B18;
        goto B20;

    B18:

    B19:
        if (ArmCondition.NE) goto B19;

    B20:

    B21:
        if (x10 == 0) goto B32;
        if (x9 != 0) goto B21;

    B23:
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_colors(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_uv(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_uv2(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_uv3(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_uv4(/* … */);
        if (x0 == 0) goto B33;
        UnityEngine.Mesh.set_uv5(/* … */);
        if (x0 == 0) goto B33;
        TailCall(UnityEngine.MeshFilter.set_mesh);

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    private void ClearVertex(int startIndex, int length)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w10, #1
        if (ArmCondition.GE) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w10, #1
        if (ArmCondition.LT) goto B13;

    B6:
        if (x9 == 0) goto B15;
        // cmp x13, x14
        // cmp x13, #0xc
        // ccmp w14, w11, #8, hs
        if (ArmCondition.LT) goto B10;

    B9:
        if (ArmCondition.NE) goto B9;

    B10:

    B11:
        // cmp x11, x9
        if (ArmCondition.HS) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void Excute(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        NoteLineView.NextExecute(/* … */);
        if (x0 != 0) goto B4;

    B6:
        UnresolvedCall();

    B7:
        if (ArmCondition.LE) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B32;

    B31:
        // cmp w9, #1
        if (ArmCondition.GE) goto B14;
        goto B21;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B32:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.LT) goto B21;

    B14:
        if (x11 == 0) goto B6;
        // cmp x14, x13
        // cmp x13, #8
        // ccmp w14, w10, #8, hs
        if (ArmCondition.LT) goto B34;

    B17:
        if (ArmCondition.NE) goto B17;

    B34:
        // cmp x10, x11

    B35:
        if (x10 == 0) goto B30;
        if (ArmCondition.NE) goto B35;

    B21:
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_colors(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_uv(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_uv2(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_uv3(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_uv4(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Mesh.set_uv5(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.MeshFilter.set_mesh(/* … */);
        return;

    B30:
        UnresolvedCall();
    }

    private int GetCenterPosition(float time, INote startNote, INote endNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B140;
        // cmp w11, w10
        if (ArmCondition.LO) goto B140;
        // cmp x9, x8
        if (ArmCondition.NE) goto B140;
        if (x8 == 0) goto B140;
        CallIndirect(x9);
        if (x21 == 0) goto B140;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        // cmp w11, w10
        if (w0 == 0) goto B18;
        if (ArmCondition.LO) goto B140;
        // cmp x9, x8
        if (ArmCondition.NE) goto B140;
        if (x9 != 0) goto B22;
        goto B25;

    B18:
        if (ArmCondition.LO) goto B140;
        // cmp x9, x8
        if (ArmCondition.NE) goto B140;
        if (x8 == 0) goto B140;
        CallIndirect(x9);
        if (x9 == 0) goto B25;

    B22:

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x9);
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B142;

    B32:

    B142:
        CallIndirect(x9);
        // fcmp s2, s3
        // fcmp s2, #0.0
        // fcmp s0, s3
        // fcmp s0, #0.0
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B63;

    B56:

    B63:
        CallIndirect(x8);
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B168;

    B74:

    B168:
        CallIndirect(x8);
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B169;

    B80:

    B169:
        CallIndirect(x8);
        if (x9 == 0) goto B173;

    B171:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B174;
        if (ArmCondition.NE) goto B171;

    B173:
        UnresolvedCall();
        goto B175;

    B174:

    B175:
        CallIndirect(x8);
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s2, s1
        // fcmp s2, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();

    B145:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        // fcmp s0, s1
        if ((w25 & (1UL << 31)) != 0) goto B137;
        goto B88;

    B148:
        // fcmp s0, s14
        // cmp w27, w25
        if (ArmCondition.GT) goto B137;

    B88:
        if (w8 != 0) goto B149;
        UnresolvedCall();

    B149:
        Live.LiveConfig.GetNoteLineCenterProgress(/* … */);
        Live.LiveConfig.GetNoteViewProgress(/* … */);
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();

    B151:
        if (w8 != 0) goto B153;
        UnresolvedCall();

    B153:
        // fcmp s0, s1
        if ((w8 & (1UL << 0)) != 0) goto B155;
        UnresolvedCall();

    B155:
        if (w8 != 0) goto B157;
        UnresolvedCall();

    B157:
        // fcmp s0, s1
        // fcmp s0, s1
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x8 == 0) goto B140;
        // cmp w22, w9
        if (ArmCondition.HS) goto B141;
        // cmp w23, w9
        if (ArmCondition.HS) goto B141;
        if (w8 != 0) goto B161;
        UnresolvedCall();

    B161:
        LiveUtility.EarlyVec2Lerp(/* … */);
        LiveUtility.EarlyVec2Lerp(/* … */);
        if (x9 == 0) goto B105;

    B103:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B103;

    B105:
        UnresolvedCall();
        goto B111;

    B110:

    B111:
        CallIndirect(x8);
        if (x0 == 0) goto B118;
        if (w9 == 0) goto B116;

    B114:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B123;
        if (ArmCondition.NE) goto B114;

    B116:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B163;
        goto B140;

    B118:
        if (w9 == 0) goto B162;

    B120:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B130;
        if (ArmCondition.NE) goto B120;

    B162:
        UnresolvedCall();
        goto B131;

    B123:
        CallIndirect(x8);
        if (x0 == 0) goto B140;

    B163:
        if (x9 == 0) goto B164;

    B126:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B129;
        if (ArmCondition.NE) goto B126;

    B164:
        UnresolvedCall();
        goto B165;

    B129:
        goto B165;

    B130:

    B131:

    B165:
        CallIndirect(x9);
        if (x0 == 0) goto B140;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.IndexOf(/* … */);
        if (x8 == 0) goto B140;
        // cmp w27, w10
        if (ArmCondition.GE) goto B148;
        if (ArmCondition.HS) goto B141;
        goto B148;

    B137:
        return Result();

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();
    }

    private static int GetPoolMultiplier(bool isCustomMusicScore)
    {
        if ((w0 & (1UL << 0)) == 0) goto B2;
        _ = ClientConfig.MusicScoreMaker.NoteLinePoolMultiplier;
        // cmp w0, #0
        return Result();

    B2:
        _ = ClientConfig.Live.NoteLinePoolMultiplier;
        // cmp w0, #0
        return Result();
    }

    private static int GetSplitMeshCount(bool isCustomMusicScore)
    {
        if ((w0 & (1UL << 0)) == 0) goto B2;
        _ = ClientConfig.MusicScoreMaker.NoteLineSplitMeshCount;
        // cmp w0, #0
        return Result();

    B2:
        _ = ClientConfig.Live.NoteLineSplitMeshCount;
        // cmp w0, #0
        return Result();
    }

    private void MeshCreate(ref int meshCount, float time, INote baseNote, int meshDataCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        NoteLineView.SetStatusValue(/* … */);
        if (x22 == 0) goto B29;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B33;

    B8:

    B33:
        CallIndirect(x8);
        // cmp w8, #4
        if (w10 != 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 == 0) goto B19;
        // cmp w22, #1
        if (ArmCondition.GE) goto B20;
        goto B27;

    B19:
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B27;

    B20:

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B29;
        // cmp x21, x9
        if (ArmCondition.HS) goto B28;
        // cmp x26, x9
        if (ArmCondition.HS) goto B28;
        NoteLineView.CalculateTrapezoidVertex(/* … */);
        NoteLineView.UpdateVertex(/* … */);
        NoteLineView.UpdateUV(/* … */);
        // cmp x26, x22
        if (ArmCondition.NE) goto B21;

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    private void NextExecute(INote baseNote, float time, ref int meshCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B51;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B51;

    B10:
        // cmp w8, #2
        if (ArmCondition.LT) goto B58;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B54;
        goto B51;

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B51;

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B21;

    B19:

    B20:

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B28;
        goto B51;

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B51;

    B28:
        // cmp w22, w8
        if (ArmCondition.GE) goto B58;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B36;
        goto B51;

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B51;

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B51;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        goto B55;

    B43:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B55:
        NoteLineView.GetCenterPosition(/* … */);
        // cmp w9, w8
        if (ArmCondition.LT) goto B49;
        // cmp w0, #2
        if (ArmCondition.LT) goto B20;
        NoteLineView.MeshCreate(/* … */);
        goto B20;

    B49:

    B58:
        return;

    B51:
        UnresolvedCall();
    }

    public void Remove(GuideNote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    public void Remove(LongNote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B4:
        UnresolvedCall();
    }

    private void SetStatusValue(float time, INote baseNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        // cmp w0, #2
        // cmp w0, #3
        if (ArmCondition.LT) goto B26;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B18;

    B26:
        if (x9 != 0) goto B19;
        goto B22;

    B17:

    B18:
        CallIndirect(x9);
        UnresolvedCall();
        if (x9 == 0) goto B22;

    B19:

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        // cmp w0, #1
        return;

    B25:
        UnresolvedCall();
    }

    public void Setup(LiveBundleBuildData bundleBuildData, string textureName, float alpha, bool isCustomMusicScore = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B33;

    B30:
        if ((w22 & (1UL << 0)) == 0) goto B34;

    B31:
        _ = ClientConfig.MusicScoreMaker.NoteLineSplitMeshCount;
        // cmp w0, #0
        _ = ClientConfig.MusicScoreMaker.NoteLinePoolMultiplier;
        goto B35;

    B32:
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
        if (w8 != 0) goto B30;

    B33:
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B31;

    B34:
        _ = ClientConfig.Live.NoteLineSplitMeshCount;
        // cmp w0, #0
        _ = ClientConfig.Live.NoteLinePoolMultiplier;

    B35:
        // cmp w0, #0
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        if (x23 == 0) goto B21;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Material.set_color(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        NoteLineView.SetupVertexArray(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnityEngine.Mesh.set_vertices(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Mesh.set_colors(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Mesh.set_uv(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Mesh.set_triangles(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Mesh.MarkDynamic(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.MeshFilter.set_mesh(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupVertexArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        if (w8 == 0) goto B9;

    B6:
        // cmp w9, #1
        if (ArmCondition.GE) goto B10;
        goto B59;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        // cmp w9, #1
        if (ArmCondition.LT) goto B59;

    B10:
        if (x10 == 0) goto B48;
        // cmp x11, x10
        // cmp x11, #8
        if (ArmCondition.HS) goto B13;
        goto B15;

    B13:

    B14:
        if (ArmCondition.NE) goto B14;

    B15:

    B16:
        if (x10 == 0) goto B47;
        if (x9 != 0) goto B16;

    B59:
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
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;
        goto B20;

    B61:
        // cmp w24, w8
        if (ArmCondition.GE) goto B46;

    B20:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B63;

    B26:
        UnresolvedCall();

    B63:
        // cmp x27, x8
        if (ArmCondition.GE) goto B34;
        if (x9 == 0) goto B48;
        // cmp x8, x10
        if (ArmCondition.HS) goto B47;
        if (x9 == 0) goto B48;
        // cmp x8, x11
        if (ArmCondition.HS) goto B47;
        if (w8 != 0) goto B63;
        goto B26;

    B34:
        if (w8 != 0) goto B64;

    B35:
        UnresolvedCall();

    B64:
        // cmp x27, x8
        if (ArmCondition.GE) goto B61;
        if (x9 == 0) goto B48;
        // cmp w10, w8
        if (ArmCondition.HS) goto B47;
        // cmp w10, w8
        if (ArmCondition.HS) goto B47;
        // cmp w12, w8
        if (ArmCondition.HS) goto B47;
        // cmp w12, w8
        if (ArmCondition.HS) goto B47;
        // cmp w11, w8
        if (ArmCondition.HS) goto B47;
        // cmp w28, w8
        if (ArmCondition.HS) goto B47;
        if (w8 != 0) goto B64;
        goto B35;

    B46:
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void UpdateUV(int vertexIndex, int meshDataIndex)
    {
        if (x9 == 0) goto B14;
        // cmp w8, w2
        if (ArmCondition.LS) goto B13;
        // cmp w10, w8
        if (ArmCondition.HS) goto B13;
        if (x11 == 0) goto B14;
        // cmp w12, w8
        if (ArmCondition.HS) goto B13;
        // cmp w10, w8
        if (ArmCondition.HS) goto B13;
        // cmp w10, w8
        if (ArmCondition.HS) goto B13;
        // cmp w8, w1
        if (ArmCondition.LS) goto B13;
        // cmp w10, w8
        if (ArmCondition.HS) goto B13;
        // cmp w10, w8
        if (ArmCondition.HS) goto B13;
        // cmp w11, w8
        if (ArmCondition.HS) goto B13;
        // cmp w10, w8
        if (ArmCondition.HS) goto B13;
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    private void UpdateVertex(int vertexIndex, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:

    B3:
        if (x9 == 0) goto B44;
        if (x8 == 0) goto B44;
        // cmp x22, x10
        if (ArmCondition.HS) goto B43;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;
        // cmp w19, w10
        if (ArmCondition.HS) goto B43;
        if (x9 == 0) goto B44;
        // cmp w25, w8
        if (ArmCondition.HS) goto B43;
        // cmp w26, w8
        if (ArmCondition.HS) goto B43;
        // cmp w27, w8
        if (ArmCondition.HS) goto B43;
        // cmp w19, w8
        if (ArmCondition.HS) goto B43;
        if (x9 == 0) goto B44;
        // cmp w25, w8
        if (ArmCondition.HS) goto B43;
        // cmp w26, w8
        if (ArmCondition.HS) goto B43;
        // cmp w27, w8
        if (ArmCondition.HS) goto B43;
        // cmp w19, w8
        if (ArmCondition.HS) goto B43;
        if (x23 == 0) goto B44;
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        if (x12 == 0) goto B44;
        // cmp x22, x8
        if (ArmCondition.HS) goto B43;
        // cmp w25, w8
        if (ArmCondition.HS) goto B43;
        if (x8 == 0) goto B44;
        // cmp w26, w13
        if (ArmCondition.HS) goto B43;
        // cmp w27, w13
        if (ArmCondition.HS) goto B43;
        // cmp w19, w13
        if (ArmCondition.HS) goto B43;
        if (x14 == 0) goto B44;
        // cmp w25, w16
        if (ArmCondition.HS) goto B43;
        // cmp w26, w16
        if (ArmCondition.HS) goto B43;
        // cmp w27, w16
        if (ArmCondition.HS) goto B43;
        // cmp w19, w16
        if (ArmCondition.HS) goto B43;
        // cmp w25, w13
        if (ArmCondition.HS) goto B43;
        if (x8 == 0) goto B44;
        // cmp w25, w9
        if (ArmCondition.HS) goto B43;
        // cmp w26, w9
        if (ArmCondition.HS) goto B43;
        // cmp w27, w9
        if (ArmCondition.HS) goto B43;
        // cmp w19, w9
        if (ArmCondition.HS) goto B43;
        // cmp x21, #0x10
        if (ArmCondition.NE) goto B3;
        return;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public Material get_Material()
    {
        return Result();
    }

    private void set_Material(Material value)
    {
        TailCall(Unresolved);
    }

}
