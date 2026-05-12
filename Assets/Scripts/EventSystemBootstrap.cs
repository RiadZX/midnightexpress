using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

// Ensures an EventSystem exists in every scene with the input module
// matching the project's Active Input Handling. Without this, UI buttons
// silently do nothing in standalone builds. With Input System, also assigns
// default actions so gamepad navigate/submit/cancel work out of the box.
public static class EventSystemBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureEventSystem()
    {
        EventSystem existing = Object.FindFirstObjectByType<EventSystem>(FindObjectsInactive.Include);
        if (existing != null)
        {
            EnsureInputModule(existing.gameObject);
            return;
        }

        GameObject go = new GameObject("EventSystem", typeof(EventSystem));
        EnsureInputModule(go);
    }

    private static void EnsureInputModule(GameObject host)
    {
#if ENABLE_INPUT_SYSTEM
        InputSystemUIInputModule module = host.GetComponent<InputSystemUIInputModule>();
        if (module == null && host.GetComponent<BaseInputModule>() == null)
        {
            module = host.AddComponent<InputSystemUIInputModule>();
        }
        if (module != null && module.actionsAsset == null)
        {
            ConfigureModuleWithDefaults(module);
        }
#else
        if (host.GetComponent<StandaloneInputModule>() == null
            && host.GetComponent<BaseInputModule>() == null)
        {
            host.AddComponent<StandaloneInputModule>();
        }
#endif
    }

#if ENABLE_INPUT_SYSTEM
    private static DefaultInputActions s_DefaultActions;

    private static void ConfigureModuleWithDefaults(InputSystemUIInputModule module)
    {
        if (s_DefaultActions == null)
        {
            s_DefaultActions = new DefaultInputActions();
            s_DefaultActions.Enable();
        }
        InputActionAsset asset = s_DefaultActions.asset;
        module.actionsAsset = asset;

        InputActionMap uiMap = asset.FindActionMap("UI");
        if (uiMap == null)
        {
            return;
        }

        AssignReference(uiMap, "Navigate", r => module.move = r);
        AssignReference(uiMap, "Submit", r => module.submit = r);
        AssignReference(uiMap, "Cancel", r => module.cancel = r);
        AssignReference(uiMap, "Point", r => module.point = r);
        AssignReference(uiMap, "Click", r => module.leftClick = r);
        AssignReference(uiMap, "MiddleClick", r => module.middleClick = r);
        AssignReference(uiMap, "RightClick", r => module.rightClick = r);
        AssignReference(uiMap, "ScrollWheel", r => module.scrollWheel = r);
    }

    private static void AssignReference(InputActionMap map, string actionName, System.Action<InputActionReference> assign)
    {
        InputAction action = map.FindAction(actionName);
        if (action != null)
        {
            assign(InputActionReference.Create(action));
        }
    }
#endif
}
