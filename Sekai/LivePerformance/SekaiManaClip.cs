// Sekai.LivePerformance.SekaiManaClip
namespace Sekai.LivePerformance;

class SekaiManaClip
{
    static SekaiManaClip()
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

    B2:
        if (x21 == 0) goto B19;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B4:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        TailJumpIndirect(x4);

    B12:
        UnresolvedCall();
    }

    public string GetFilePathSecond()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B4:
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        TailJumpIndirect(x4);

    B12:
        UnresolvedCall();
    }

    public int GetSeekFrame(double seekTimeSec, bool loop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 0)) == 0) goto B5;
        // fcmp d0, d1
        if (ArmCondition.LT) goto B13;
        UnresolvedCall();
        goto B13;

    B5:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Math.Min(/* … */);

    B13:
        // fcmp d0, d1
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

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B8:
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

    public void ReplaceMovieInfo(MovieInfo movieInfo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;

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

    B6:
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

    public void SetupManaMaterial(CriManaMovieMaterial movieMaterial, bool setTargetMeshMaterial, Texture gridTexture)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B71;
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
        if (x25 == 0) goto B71;
        UnityEngine.Material.set_shader(/* … */);

    B10:
        if (x8 == 0) goto B71;
        if ((w9 & (1UL << 0)) == 0) goto B16;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        goto B75;

    B16:
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:

    B75:
        if (x24 == 0) goto B71;
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        if (x8 == 0) goto B71;
        LivePerformance.SekaiManaClip.SetShaderBlendMode(/* … */);

    B77:
        // cmp w9, #1
        if (ArmCondition.NE) goto B39;
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x24 == 0) goto B71;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.EQ) goto B44;

    B28:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x24 == 0) goto B71;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.EQ) goto B49;

    B33:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x24 == 0) goto B71;
        UnityEngine.Material.DisableKeyword(/* … */);
        goto B84;

    B39:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x24 == 0) goto B71;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B28;

    B44:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x24 == 0) goto B71;
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp w9, #1
        if (ArmCondition.NE) goto B33;

    B49:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x24 == 0) goto B71;
        UnityEngine.Material.EnableKeyword(/* … */);

    B84:
        if (x8 == 0) goto B71;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        if (x24 == 0) goto B71;
        UnityEngine.Material.SetInt(/* … */);
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<CriWare.CriMana.Player.ShaderDispatchCallback>(/* … */);
        if (x21 == 0) goto B71;
        UnresolvedCall();
        if (w20 == 0) goto B68;
        if (x20 == 0) goto B68;
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B70;

    B68:
        return;

    B69:

    B70:
        TailJumpIndirect(x4);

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

    private void set_Resolver(IManaResolver value)
    {
        TailCall(Unresolved);
    }

}
