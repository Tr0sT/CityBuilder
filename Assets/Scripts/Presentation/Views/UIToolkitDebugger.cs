#nullable enable

using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.Views
{
    [RequireComponent(typeof(UIDocument))]
    public class UIToolkitDebugger : MonoBehaviour
    {
        private UIDocument? _uiDocument;
        
        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            
            if (_uiDocument == null)
            {
                Debug.LogError("UIToolkitDebugger: UIDocument is null!");
                return;
            }
            
            Debug.Log($"UIToolkitDebugger: PanelSettings = {_uiDocument.panelSettings}");
            Debug.Log($"UIToolkitDebugger: PanelSettings name = {_uiDocument.panelSettings?.name}");
        }
        
        private void Start()
        {
            if (_uiDocument == null) return;
            
            var root = _uiDocument.rootVisualElement;
            
            root.RegisterCallback<MouseDownEvent>(evt =>
            {
                Debug.Log($"UIToolkitDebugger: MouseDownEvent! Position: {evt.mousePosition}");
            }, TrickleDown.TrickleDown);
            
            root.RegisterCallback<PointerDownEvent>(evt =>
            {
                Debug.Log($"UIToolkitDebugger: PointerDownEvent! Position: {evt.position}");
            }, TrickleDown.TrickleDown);
            
            root.RegisterCallback<ClickEvent>(evt =>
            {
                Debug.Log($"UIToolkitDebugger: ClickEvent!");
            }, TrickleDown.TrickleDown);
            
            Debug.Log("UIToolkitDebugger: All callbacks registered with TrickleDown");
        }
    }
}
