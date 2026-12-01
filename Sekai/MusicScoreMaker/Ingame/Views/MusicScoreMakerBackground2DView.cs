// Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicScoreMakerBackground2DView
{
    public MusicScoreMakerBackground2DView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustCameraClipPlanes()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B22;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B10:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s8, s0
        if (ArmCondition.PL) goto B22;
        if (x0 == 0) goto B23;
        // fcmp s0, s1
        UnityEngine.Camera.set_nearClipPlane(/* … */);
        if (x19 == 0) goto B23;
        _ = UnityEngine.Camera.nearClipPlane;
        // fcmp s0, s1
        TailCall(UnityEngine.Camera.set_farClipPlane);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void ClearJacket()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B32;
        goto B6;

    B4:
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B5:
        if (x8 == 0) goto B31;

    B6:
        // cmp x23, x9
        if (ArmCondition.GE) goto B32;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x8 == 0) goto B31;
        // cmp x23, x9
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B31;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B24;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B18:
        if (x8 == 0) goto B31;
        // cmp x23, x9
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B31;
        _ = UnityEngine.SpriteRenderer.sprite;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.Destroy(/* … */);

    B24:
        if (x8 == 0) goto B31;
        // cmp x23, x9
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B31;
        // cmp x23, x9
        if (ArmCondition.HS) goto B33;
        if (x0 != 0) goto B4;

    B31:
        UnresolvedCall();

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private IEnumerator DeactivateNextFrame()
    {
        // Generated implementations: 6, 276 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private UniTask DeactivateNextFrameAsync()
    {
        // Async MoveNext: 724 bytes, 41 blocks, 15 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 736 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.ClearJacket(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B10:
        if (w8 == 0) goto B20;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B12:
        if (w8 == 0) goto B23;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B14:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B28;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B18:
        if (x0 == 0) goto B32;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B21:
        if (x0 == 0) goto B32;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 != 0) goto B13;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B24:
        return;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B26:
        if (x0 == 0) goto B32;
        UnityEngine.Camera.set_targetTexture(/* … */);

    B28:
        if (x0 == 0) goto B32;
        UnityEngine.RenderTexture.Release(/* … */);
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B32:
        UnresolvedCall();
    }

    public RenderTexture GetBackgroundTexture()
    {
        return Result();
    }

    private void LoadDefaultBackground()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x0 == 0) goto B14;
        UnityEngine.SpriteRenderer.set_sprite(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B28;
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B26;
        CallIndirect(x9);
        if (x19 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnEnable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B5:
        return;
    }

    private void RenderBackground()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Camera.Render);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask RenderOnEnableAsync()
    {
        // Async MoveNext: 1152 bytes, 69 blocks, 30 conditional branches.
        // Async call: UnityEngine.Camera.Render x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetBrightness(float brightness)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        // fcmp s8, s0
        // fcmp s8, #0.0
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B8:
        if (x8 != 0) goto B13;
        goto B24;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (x0 == 0) goto B39;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 == 0) goto B24;

    B13:
        goto B15;

    B14:
        if (x8 == 0) goto B39;

    B15:
        // cmp x24, x9
        if (ArmCondition.GE) goto B24;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        goto B20;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B20:
        if (x8 == 0) goto B39;
        // cmp x24, x9
        if (ArmCondition.HS) goto B40;
        if (x0 == 0) goto B39;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        goto B14;

    B24:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B39;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w9 == 0) goto B32;

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B29:
        if ((w20 & (1UL << 0)) == 0) goto B35;
        goto B38;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B28;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B33:
        if (x0 == 0) goto B39;
        UnityEngine.Camera.Render(/* … */);
        if ((w20 & (1UL << 0)) != 0) goto B38;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    public void SetJacket(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public UniTask SetJacketAsync(int musicId, CancellationToken ct)
    {
        // Async MoveNext: 2572 bytes, 176 blocks, 63 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAssetAsync<object> x1
        // Async call: Sekai.AssetBundleUtility.UnloadAssetBundle x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.ClearJacket x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Async call: UnityEngine.Object.op_Inequality x3
        // Async call: UnityEngine.Sprite.Create x1
        // Async call: UnityEngine.SpriteRenderer.set_sprite x1
        // Generated implementations: 2, 2584 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.Setup);
    }

    public void Setup(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public UniTask SetupAsync(int musicId, CancellationToken ct)
    {
        // Async MoveNext: 1472 bytes, 95 blocks, 37 conditional branches.
        // Async call: CP.GameObjectUtility.ChangeLayer x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.AdjustCameraClipPlanes x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.LoadDefaultBackground x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerBackground2DView.SetupRenderTexture x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_layer x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupRenderTexture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B5:
        if (w8 == 0) goto B21;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        _ = UnityEngine.Screen.width;
        // cmp w0, #0
        if (ArmCondition.LE) goto B22;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        // cmp w0, #0
        if (ArmCondition.LE) goto B23;

    B15:
        _ = UnityEngine.Screen.height;
        // cmp w9, #1
        if (ArmCondition.NE) goto B24;

    B16:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B36;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B21:
        UnresolvedCall();
        goto B6;

    B22:
        _ = UnityEngine.Screen.height;
        // cmp w0, #0
        if (ArmCondition.GT) goto B15;

    B23:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B16;

    B24:
        if (w8 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B40;
        goto B52;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B36;

    B28:
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B36;

    B32:
        if (x0 == 0) goto B63;
        UnityEngine.RenderTexture.Release(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();

    B36:
        if (w8 == 0) goto B49;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B50;
        goto B52;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B52;

    B40:
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        // cmp w0, w20
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        // cmp w0, w21
        if (ArmCondition.EQ) goto B52;

    B44:
        if (x0 == 0) goto B63;
        UnityEngine.RenderTexture.Release(/* … */);
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        if (x0 == 0) goto B63;
        CallIndirect(x9);
        if (x0 == 0) goto B63;
        UnityEngine.RenderTexture.Create(/* … */);
        goto B52;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B52;

    B50:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B63;
        UnityEngine.Object.set_name(/* … */);
        UnresolvedCall();

    B52:
        if (w9 == 0) goto B55;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B56;
        goto B62;

    B55:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B56:
        if (x0 == 0) goto B63;
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (w9 == 0) goto B61;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;

    B59:
        if (x0 == 0) goto B63;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B61:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B59;

    B62:
        return;

    B63:
        UnresolvedCall();
    }

}
