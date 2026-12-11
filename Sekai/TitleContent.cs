// Sekai.TitleContent
namespace Sekai;

class TitleContent
{
    public TitleContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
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

    B63:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B57;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Live2D.Live2DModel.set_IsRender(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 != 0) goto B4;
        goto B20;

    B56:
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B57;
        System.Array.Clear(/* … */);
        goto B57;

    B14:

    B57:
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B58:
        // cmp w21, w8
        if (ArmCondition.GE) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        Live2D.Live2DModelLoader.Destroy(/* … */);
        if (x0 != 0) goto B58;

    B20:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B24;
        System.Array.Clear(/* … */);

    B24:
        UnresolvedCall();
        if (x0 != 0) goto B27;

    B25:
        return;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B27:
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B40;
        if (x0 == 0) goto B41;
        UIMovieTextureBase.IsMoviePreloaded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (x0 == 0) goto B42;
        CallIndirect(x9);

    B67:
        if (x0 == 0) goto B68;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        goto B29;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return;

    B68:
        UnresolvedCall();
        goto B43;

    B40:
        UnresolvedCall();
        goto B43;

    B41:
        UnresolvedCall();
        goto B43;

    B42:
        UnresolvedCall();

    B43:
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FinishIntroduction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(AssetBundleLoader loader)
    {
        UnresolvedCall();
        return;
    }

    private void LoadLive2D()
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

    B2:
        if (x8 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B95;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B11:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x27 == 0) goto B41;
        if (x0 == 0) goto B42;
        Live2D.Live2DManager.GetModelLoader(/* … */);
        if (w8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B101;
        if (x23 == 0) goto B50;
        Live2D.Live2DModelLoader.LoadAssetBundle(/* … */);
        goto B101;

    B20:
        if (x23 == 0) goto B49;
        Live2D.Live2DModelLoader.LoadResource(/* … */);

    B101:
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        if ((w8 & (1UL << 0)) != 0) goto B103;
        UnresolvedCall();

    B103:
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:
        if (x0 == 0) goto B40;
        Live2D.Live2DManager.InstantiateModel<object>(/* … */);
        if (x1 == 0) goto B43;
        if (x0 == 0) goto B39;
        Live2D.Live2DModelView<object>.BindModel(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B37;
        Live2D.Live2DModel.set_IsRender(/* … */);
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B47;
        Live2D.Live2DRenderStudio.SetStandPosition(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        UnresolvedCall();
        goto B6;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B51;

    B38:
        UnresolvedCall();
        goto B51;

    B39:
        UnresolvedCall();
        goto B51;

    B40:
        UnresolvedCall();
        goto B51;

    B41:
        UnresolvedCall();
        goto B51;

    B42:
        UnresolvedCall();
        goto B51;

    B43:
        UnresolvedCall();
        goto B51;

    B44:
        UnresolvedCall();
        goto B51;

    B45:
        UnresolvedCall();
        goto B51;

    B46:
        UnresolvedCall();
        goto B51;

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B36;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask LoadMovie(CancellationToken ct)
    {
        // Async MoveNext: 2436 bytes, 147 blocks, 57 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 3, 2496 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnFinishMovie(TitleContent.MovieElement element)
    {
        // Async MoveNext: 1460 bytes, 97 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.TitleContent.<>c__DisplayClass20_0..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayMovie()
    {
        // Async MoveNext: 1180 bytes, 68 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.TitleContent.<>c__DisplayClass19_0..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 3, 1384 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup()
    {
        // Async MoveNext: 1512 bytes, 95 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.TitleContent.LoadLive2D x1
        // Async call: Sekai.TitleContent.LoadMovie x1
        // Async call: Sekai.TitleContent.PlayMovie x1
        // Async call: Sekai.TitleContent.SetupBackground x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupBackground()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B6:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        // cmp w20, w0, lsl #1
        if (ArmCondition.LE) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.Transform.set_localScale);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public TitleContent.ContentStatus get_Status()
    {
        return Result();
    }

    private void set_Status(TitleContent.ContentStatus value)
    {
        return;
    }

}
