// Sekai.SekaiSingletonManager
namespace Sekai;

class SekaiSingletonManager
{
    public SekaiSingletonManager()
    {
        TailCall(CP.SingletonManager..ctor);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if ((w19 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if ((w19 & (1UL << 0)) != 0) goto B2;

    B4:
        if (w8 == 0) goto B6;
        TailCall(System.GC.Collect);

    B6:
        UnresolvedCall();
        TailCall(System.GC.Collect);
    }

    private void OnApplicationQuit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Canvas.GetDefaultCanvasMaterial(/* … */);
        UnityEngine.Shader.Find(/* … */);
        if (x20 == 0) goto B4;
        UnityEngine.Material.set_shader(/* … */);
        TailCall(CP.SingletonManager.DestroyAll);

    B4:
        UnresolvedCall();
    }

    public override void OnFinalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.SingletonMonoBehaviour<object>.OnFinalize(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Application.LogCallback>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Application.remove_logMessageReceived);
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
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B72;
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B7:
        if (w8 == 0) goto B73;
        UnresolvedCall();
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B12;
        goto B13;

    B11:
        UnresolvedCall();
        if (x21 == 0) goto B13;

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B13:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B73;
        UnresolvedCall();
        if (w8 == 0) goto B17;
        if (x21 != 0) goto B18;
        goto B19;

    B17:
        UnresolvedCall();
        if (x21 == 0) goto B19;

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B19:
        // cmp w8, #2
        if (ArmCondition.LS) goto B73;
        UnresolvedCall();
        if (w8 == 0) goto B23;
        if (x21 != 0) goto B24;
        goto B25;

    B23:
        UnresolvedCall();
        if (x21 == 0) goto B25;

    B24:
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B25:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B73;
        UnresolvedCall();
        if (w8 == 0) goto B29;
        if (x21 != 0) goto B30;
        goto B31;

    B29:
        UnresolvedCall();
        if (x21 == 0) goto B31;

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B74;

    B31:
        // cmp w8, #4
        if (ArmCondition.LS) goto B73;
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        MessagePack.Resolvers.CompositeResolver.RegisterAndSetAsDefault(/* … */);
        CP.FramerateUtility.SetFrameRate(/* … */);
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B38;
        goto B43;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B43;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B43;
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B72;
        UnityEngine.Object.set_name(/* … */);

    B43:
        if (w8 == 0) goto B47;
        if (w8 == 0) goto B48;

    B45:
        _ = EnvironmentConfig.EnableDebugger;
        if (w0 != 0) goto B49;
        goto B52;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B48:
        UnresolvedCall();
        _ = EnvironmentConfig.EnableDebugger;
        if (w0 == 0) goto B52;

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        SRDebug.Init(/* … */);

    B52:
        CP.JWTSerializer.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<CP.LogUtilityIO>(/* … */);
        if (x20 == 0) goto B72;
        CP.LogUtilityIO.LoadLogSettings(/* … */);
        UnresolvedCall();
        CallConstructor<LogTimeGetter>(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        CP.LogUtility.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<CP.LogUtility.OutputErrorDelegate>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CP.LogUtility.OutputErrorReportDelegate>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Application.LogCallback>(/* … */);
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Application.add_logMessageReceived(/* … */);
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        EnvironmentConfig.SetupLogFliter(/* … */);
        CP.SingletonManager.OnInitialize(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B72;
        FontAssetManager.SetupBuiltinFontAsset(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B72;
        // cmp w8, #0
        UnityEngine.Screen.set_autorotateToLandscapeLeft(/* … */);
        UnityEngine.Screen.set_autorotateToLandscapeRight(/* … */);
        ApplicationLocalVersionData.LoadFromStorage(/* … */);
        if (w8 == 0) goto B69;
        if (w8 == 0) goto B70;

    B63:
        if (w8 == 0) goto B71;

    B64:
        UnresolvedCall();
        _ = EnvironmentConfig.VersionData;
        if (x0 == 0) goto B72;
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        Core.Rendering.RenderConfig.ApplyURP(/* … */);
        UnityEngine.Canvas.GetDefaultCanvasMaterial(/* … */);
        UnityEngine.Shader.Find(/* … */);
        if (x19 == 0) goto B72;
        TailCall(UnityEngine.Material.set_shader);

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B63;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B64;

    B71:
        UnresolvedCall();
        goto B64;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.targetFrameRate;
        _ = UnityEngine.Time.timeScale;
        return;
    }

    public static float get_DeltaTimeK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
