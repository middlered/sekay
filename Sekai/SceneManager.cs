// Sekai.SceneManager
namespace Sekai;

class SceneManager
{
    public SceneManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void AddScene(SceneManager.Scene scene)
    {
        // Async MoveNext: 1116 bytes, 67 blocks, 22 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.UserDataManager.ResetUpdateHandler x1
        // Async call: System.Array.Clear x1
        // Async call: System.Enum.ToString x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Async call: UnityEngine.Object.get_name x1
        // Async call: UnityEngine.SceneManagement.Scene.GetRootGameObjects x1
        // Async call: UnityEngine.SceneManagement.SceneManager.GetActiveScene x1
        // Async call: UnityEngine.SceneManagement.SceneManager.GetSceneByName x1
        // Async call: UnityEngine.SceneManagement.SceneManager.LoadSceneAsync x1
        // Async call: UnityEngine.SceneManagement.SceneManager.SetActiveScene x1
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public T GetActiveSceneComponent<T>(bool validInactive = false)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnityEngine.SceneManagement.SceneManager.GetActiveScene(/* … */);
        UnityEngine.SceneManagement.Scene.GetRootGameObjects(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B7:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        goto B3;

    B16:
        UnresolvedCall();
    }

    protected override void OnInitialize()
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

    B2:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.SceneManagement.SceneManager.GetActiveScene(/* … */);
        _ = UnityEngine.SceneManagement.Scene.name;
        if (w9 == 0) goto B62;
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B63;

    B59:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B64;

    B9:
        System.Array.GetEnumerator(/* … */);

    B10:
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x21 == 0) goto B41;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 == 0) goto B42;
        // cmp x8, x9
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B30;

    B29:

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B60:
        if (x9 == 0) goto B61;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B61:
        UnresolvedCall();
        goto B65;

    B62:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B59;

    B63:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B9;

    B64:
        UnresolvedCall();

    B36:

    B65:
        CallIndirect(x9);

    B38:
        if (x20 != 0) goto B46;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B46:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B60;
        goto B38;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RemoveScene(SceneManager.Scene scene)
    {
        // Async MoveNext: 1012 bytes, 59 blocks, 19 conditional branches.
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Enum.ToString x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.get_name x1
        // Async call: UnityEngine.SceneManagement.Scene.GetRootGameObjects x1
        // Async call: UnityEngine.SceneManagement.SceneManager.GetSceneByName x1
        // Async call: UnityEngine.SceneManagement.SceneManager.SetActiveScene x1
        // Async call: UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync x1
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void RequestScene(SceneManager.Scene scene)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        UserDataManager.ResetUpdateHandler(/* … */);
        // cmp w8, #3
        if (ArmCondition.LE) goto B45;
        // cmp w9, #2
        if (ArmCondition.LO) goto B5;
        // cmp w8, #8
        if (ArmCondition.NE) goto B11;
        // cmp w20, #8
        if (ArmCondition.EQ) goto B26;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B26;
        if (w20 == 0) goto B19;
        goto B26;

    B45:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;

    B5:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B23;
        goto B24;

    B7:
        // cmp w20, #8
        if (ArmCondition.HI) goto B29;
        // tst w8, w9
        if (ArmCondition.EQ) goto B18;
        if (w8 != 0) goto B27;
        goto B31;

    B11:
        // cmp w20, #1
        if (ArmCondition.NE) goto B24;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B23;
        goto B24;

    B18:
        // tst w8, #3
        if (ArmCondition.EQ) goto B25;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.FadeOut(/* … */);

    B23:

    B24:

    B25:
        if (w20 == 0) goto B30;

    B26:
        if (w8 == 0) goto B31;

    B27:
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B32;
        goto B47;

    B29:
        if (w20 != 0) goto B26;

    B30:
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (w8 != 0) goto B27;

    B31:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B47;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.ExitScene(/* … */);

    B47:
        CP.SystemUtility.SafeCallback(/* … */);
        System.Enum.ToString(/* … */);
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.SceneManagement.SceneManager.LoadScene(/* … */);
        return;

    B37:
        UnresolvedCall();
    }

    public void add_OnExitScene(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    public SceneManager.Scene get_CurrentScene()
    {
        return Result();
    }

    public SceneManager.Scene get_NextScene()
    {
        return Result();
    }

    public SceneManager.Scene get_PrevScene()
    {
        return Result();
    }

    public SceneManager.Scene get_SubScene()
    {
        return Result();
    }

    public void remove_OnExitScene(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    private void set_CurrentScene(SceneManager.Scene value)
    {
        return;
    }

    private void set_NextScene(SceneManager.Scene value)
    {
        return;
    }

    private void set_PrevScene(SceneManager.Scene value)
    {
        return;
    }

    private void set_SubScene(SceneManager.Scene value)
    {
        return;
    }

}
