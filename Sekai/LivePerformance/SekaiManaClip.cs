// Sekai.LivePerformance.SekaiManaClip
namespace Sekai.LivePerformance;

class SekaiManaClip
{
    static SekaiManaClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public SekaiManaClip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Guid.NewGuid(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Playables.PlayableBehaviour>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Playables.PlayableAsset..ctor);
    }

    public void AddMeshInfo(string targetMeshName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B10;
        goto B19;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(UnityEngine.Debug.LogWarning);

    B9:
        CallIndirect(x8);
        if (x22 == 0) goto B19;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B15:
        if (x0 == 0) goto B19;
        TailCall(Unresolved);

    B17:
        CallIndirect(x8);
        if (x0 != 0) goto B15;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        TailCall(UnityEngine.Playables.ScriptPlayable<object>.op_Implicit);
    }

    public string GetFilePath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B17;
        if (x19 == 0) goto B15;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B15:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogWarning(/* … */);

    B17:
        return Result();

    B10:

    B11:
        TailJumpIndirect(x4);
    }

    public string GetFilePathSecond()
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B17;
        if (x19 == 0) goto B15;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B15:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Debug.LogWarning(/* … */);

    B17:
        return Result();

    B10:

    B11:
        TailJumpIndirect(x4);
    }

    public int GetSeekFrame(double seekTimeSec, bool loop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp d8, #0.0
        if (ArmCondition.PL) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        return Result();

    B20:
        if ((w19 & (1UL << 0)) == 0) goto B23;
        // fcmp d8, d1
        if (ArmCondition.LT) goto B26;
        UnresolvedCall();
        goto B26;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        System.Math.Min(/* … */);

    B26:
        // fcmp d8, d0
        return Result();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        LivePerformance.ManaMeshInfo.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ReleaseMovieMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B11:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Debug.LogWarning);

    B8:
        TailJumpIndirect(x3);
    }

    public void ReplaceMovieInfo(MovieInfo movieInfo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B3;

    B9:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        System.Nullable<__Il2CppFullySharedGenericStructType>.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        return;
    }

    private int RoundNegativeSeekFrame(double seekFrame)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp d0, d1
        return Result();
    }

    public void SetResolver(IManaResolver resolver)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x20 == 0) goto B10;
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
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void SetShaderBlendMode(SekaiManaClip.ShaderBlendMode blendMode, Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w21, #5
        if (ArmCondition.HI) goto B5;
        if (w8 != 0) goto B7;
        goto B6;

    B5:
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        UnityEngine.Material.SetInt(/* … */);
        TailCall(UnityEngine.Material.SetInt);

    B9:
        UnresolvedCall();
    }

    public void SetupManaMaterial(CriManaMovieMaterial movieMaterial, bool setTargetMeshMaterial, Texture gridTexture, Nullable<Vector2> gridTiling)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B119;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B119:
        UnresolvedCall();
        CallConstructor<LivePerformance.SekaiManaClip.<>c__DisplayClass56_0>(/* … */);
        if (x22 == 0) goto B71;
        UnresolvedCall();
        // cmp w8, #0
        if (x9 == 0) goto B71;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Object.name;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B71;
        UnityEngine.Shader.Find(/* … */);
        if (x27 == 0) goto B71;
        UnityEngine.Material.set_shader(/* … */);

    B10:
        if (x8 == 0) goto B71;
        // cmp w8, #0
        if (w9 != 0) goto B91;
        UnresolvedCall();

    B91:
        if (x26 == 0) goto B71;
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        if (x8 == 0) goto B71;
        LivePerformance.SekaiManaClip.SetShaderBlendMode(/* … */);

    B77:
        // cmp w9, #1
        if (ArmCondition.NE) goto B39;
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        if (x26 == 0) goto B71;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.EQ) goto B44;

    B28:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        if (x26 == 0) goto B71;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.EQ) goto B49;

    B33:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        if (x26 == 0) goto B71;
        UnityEngine.Material.DisableKeyword(/* … */);
        goto B84;

    B39:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        if (x26 == 0) goto B71;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B28;

    B44:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        if (x26 == 0) goto B71;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B33;

    B49:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x26 == 0) goto B71;
        UnityEngine.Material.EnableKeyword(/* … */);

    B84:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        if (x26 == 0) goto B71;
        UnityEngine.Material.SetInt(/* … */);
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        UnityEngine.Material.SetTexture(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B105;
        if ((w9 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B109;
        goto B110;

    B105:
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
        goto B111;

    B108:
        if ((w9 & (1UL << 0)) != 0) goto B110;

    B109:
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();

    B111:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        if (x23 == 0) goto B71;
        UnityEngine.Material.SetTextureScale(/* … */);
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<CriWare.CriMana.Player.ShaderDispatchCallback>(/* … */);
        if (x23 == 0) goto B71;
        UnresolvedCall();
        if (w20 == 0) goto B118;
        if (x20 == 0) goto B118;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B117;

    B69:

    B117:
        CallIndirect(x8);

    B118:
        return;

    B71:
        UnresolvedCall();
    }

    private Nullable<SekaiManaClip.MovieInfoStruct> StructToMovieInfo(MovieInfo movieInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B4:
        return Result();
    }

    public static float get_DebugMovieStartTimeOffset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public double get_FrameRate()
    {
        return Result();
    }

    public bool get_IsMovieInfoReady()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        return Result();
    }

    private IManaResolver get_Resolver()
    {
        return Result();
    }

    public ClipCaps get_clipCaps()
    {
        return Result();
    }

    public override double get_duration()
    {
        // fcmp d0, #0.0
        return Result();
    }

    public static void set_DebugMovieStartTimeOffset(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    private void set_Resolver(IManaResolver value)
    {
        TailCall(Unresolved);
    }

}
