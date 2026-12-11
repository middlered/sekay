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
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();

    B1:
        if ((w19 & (1UL << 0)) == 0) goto B4;
        return;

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
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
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
        goto B109;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B109;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B109;
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B72;
        UnityEngine.Object.set_name(/* … */);

    B109:
        if (w8 == 0) goto B113;
        if (w8 == 0) goto B114;

    B111:
        _ = EnvironmentConfig.EnableDebugger;
        if (w0 != 0) goto B115;
        goto B52;

    B113:
        UnresolvedCall();
        if (w8 != 0) goto B111;

    B114:
        UnresolvedCall();
        _ = EnvironmentConfig.EnableDebugger;
        if (w0 == 0) goto B52;

    B115:
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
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
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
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
        UnityEngine.Screen.set_autorotateToLandscapeLeft(/* … */);
        UnityEngine.Screen.set_autorotateToLandscapeRight(/* … */);
        ApplicationLocalVersionData.LoadFromStorage(/* … */);
        if (w8 == 0) goto B84;
        if ((w8 & (1UL << 0)) == 0) goto B121;

    B62:
        if (w8 == 0) goto B122;

    B120:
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

    B84:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B121:
        UnresolvedCall();
        if (w8 != 0) goto B120;

    B122:
        UnresolvedCall();
        goto B120;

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
