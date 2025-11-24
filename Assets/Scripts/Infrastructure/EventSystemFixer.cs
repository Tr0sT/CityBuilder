#nullable enable

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Infrastructure
{
    public class EventSystemFixer : MonoBehaviour
    {
        private void Awake()
        {
            var allEventSystems = FindObjectsOfType<EventSystem>(true);
            
            Debug.Log($"EventSystemFixer: Found {allEventSystems.Length} EventSystem components");
            
            foreach (var eventSystem in allEventSystems)
            {
                var inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
                
                if (inputModule != null)
                {
                    Debug.Log($"EventSystemFixer: GameObject '{eventSystem.gameObject.name}' has InputSystemUIInputModule - disabling old EventSystem component");
                    eventSystem.enabled = false;
                }
                else
                {
                    Debug.Log($"EventSystemFixer: GameObject '{eventSystem.gameObject.name}' has no InputSystemUIInputModule - keeping EventSystem enabled");
                }
            }
            
            var allInputModules = FindObjectsOfType<InputSystemUIInputModule>(true);
            Debug.Log($"EventSystemFixer: Found {allInputModules.Length} InputSystemUIInputModule components");
            
            foreach (var module in allInputModules)
            {
                Debug.Log($"InputSystemUIInputModule on '{module.gameObject.name}': enabled={module.enabled}");
            }
        }
    }
}
