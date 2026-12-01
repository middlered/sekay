// Sekai.Mysekai.EditGameState
namespace Sekai.Mysekai;

class EditGameState
{
    public EditGameState()
    {
        TailCall(System.Object..ctor);
    }

    private static UniTask ForceCancelFixtureActionAsync(NPCAvatarPresenter npc)
    {
        // Async MoveNext: 1252 bytes, 72 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceCancelFixtureAction x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnEnter()
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        if (x20 == 0) goto B27;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ShowGridEventData>(/* … */);
        if (x20 == 0) goto B27;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B32;
        if (x1 == 0) goto B9;

    B31:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B13;
        goto B27;

    B32:
        UnresolvedCall();
        if (x1 != 0) goto B31;

    B9:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;

    B13:
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B18;

    B15:
        if (x19 != 0) goto B34;
        goto B27;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B27;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.HideTweetsEvent>(/* … */);
        if (x20 == 0) goto B27;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x0 == 0) goto B27;
        Mysekai.FieldCamera.ChangeState(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        return;

    B27:
        UnresolvedCall();
    }

    public void OnExit()
    {
        // Generated implementations: 2, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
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

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B24;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        Mysekai.PlayerAvatarPresenter.Show(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B14;
        if (x20 == 0) goto B15;

    B12:
        if (x19 != 0) goto B29;
        goto B24;

    B14:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B24;

    B29:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ShowTweetsEvent>(/* … */);
        if (x20 == 0) goto B24;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        Mysekai.Site.SiteObjectManager.ShowAll(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
