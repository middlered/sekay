// Sekai.WorldMapAreaContainer
namespace Sekai;

class WorldMapAreaContainer
{
    public WorldMapAreaContainer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DisableCollider()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void EnableCollider()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void Highlight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x20 == 0) goto B11;
        UnityEngine.Renderer.set_sortingLayerName(/* … */);

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Lowlight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x20 == 0) goto B11;
        UnityEngine.Renderer.set_sortingLayerName(/* … */);

    B9:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public int get_AreaId()
    {
        return Result();
    }

    public Vector2 get_ColliderSize()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.BoxCollider2D.get_size);

    B2:
        UnresolvedCall();
    }

    public Transform get_CurrentIconRoot()
    {
        return Result();
    }

    public EventSystemGestureHandler get_GestureHandler()
    {
        return Result();
    }

    public Transform get_HUDBalloonRoot()
    {
        return Result();
    }

    public Transform get_HUDIconRoot()
    {
        return Result();
    }

    public Transform get_HUDNameRoot()
    {
        return Result();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.GameObject.activeSelf;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_IsLock(bool value)
    {
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
