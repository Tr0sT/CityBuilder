#nullable enable

using Domain.Models;
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.Views
{
    [RequireComponent(typeof(UIDocument))]
    public class BuildingSelectionView : MonoBehaviour
    {
        private UIDocument? _uiDocument;
        private VisualElement? _root;
        private Button? _houseButton;
        private Button? _farmButton;
        private Button? _mineButton;

        public event Action<BuildingType>? OnBuildingSelected;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            _root = _uiDocument.rootVisualElement;
            
            Debug.Log($"BuildingSelectionView Awake: UIDocument = {_uiDocument != null}, PanelSettings = {_uiDocument?.panelSettings != null}");
            Debug.Log($"Root element children count: {_root?.childCount}");
        }
        
        private void Start()
        {
            if (_root != null)
            {
                _root.RegisterCallback<PointerDownEvent>(evt =>
                {
                    Debug.Log($"ROOT PointerDownEvent! Position: {evt.position}, Target: {evt.target}");
                });
                
                _root.RegisterCallback<ClickEvent>(evt =>
                {
                    Debug.Log($"ROOT ClickEvent! Target: {evt.target}");
                });
                
                _root.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            }
        }
        
        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            Debug.Log("Root GeometryChangedEvent - layout is ready");
            _root?.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            InitializeElements();
        }

        private void InitializeElements()
        {
            _houseButton = _root?.Q<Button>("HouseButton");
            _farmButton = _root?.Q<Button>("FarmButton");
            _mineButton = _root?.Q<Button>("MineButton");

            Debug.Log($"BuildingSelectionView: HouseButton found = {_houseButton != null}");
            Debug.Log($"BuildingSelectionView: FarmButton found = {_farmButton != null}");
            Debug.Log($"BuildingSelectionView: MineButton found = {_mineButton != null}");
            Debug.Log($"BuildingSelectionView: Root element = {_root != null}");

            if (_houseButton != null)
            {
                _houseButton.pickingMode = PickingMode.Position;
                _houseButton.SetEnabled(true);
                Debug.Log($"HouseButton: pickingMode = {_houseButton.pickingMode}, enabled = {_houseButton.enabledSelf}, visible = {_houseButton.visible}");
                Debug.Log($"HouseButton: worldBound = {_houseButton.worldBound}, layout = {_houseButton.layout}");
                
                _houseButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    Debug.Log($"House button PointerDownEvent! Position: {evt.position}");
                });
                
                _houseButton.RegisterCallback<PointerUpEvent>(evt =>
                {
                    Debug.Log($"House button PointerUpEvent! Position: {evt.position}");
                });
                
                _houseButton.RegisterCallback<ClickEvent>(evt =>
                {
                    Debug.Log("House button ClickEvent triggered!");
                    OnBuildingSelected?.Invoke(BuildingType.House);
                });
                
                _houseButton.clicked += () =>
                {
                    Debug.Log("House button clicked event!");
                    OnBuildingSelected?.Invoke(BuildingType.House);
                };
            }

            if (_farmButton != null)
            {
                _farmButton.pickingMode = PickingMode.Position;
                _farmButton.SetEnabled(true);
                Debug.Log($"FarmButton: pickingMode = {_farmButton.pickingMode}, enabled = {_farmButton.enabledSelf}, visible = {_farmButton.visible}");
                
                _farmButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    Debug.Log($"Farm button PointerDownEvent! Position: {evt.position}");
                });
                
                _farmButton.RegisterCallback<ClickEvent>(evt =>
                {
                    Debug.Log("Farm button ClickEvent triggered!");
                    OnBuildingSelected?.Invoke(BuildingType.Farm);
                });
                
                _farmButton.clicked += () =>
                {
                    Debug.Log("Farm button clicked event!");
                    OnBuildingSelected?.Invoke(BuildingType.Farm);
                };
            }

            if (_mineButton != null)
            {
                _mineButton.pickingMode = PickingMode.Position;
                _mineButton.SetEnabled(true);
                Debug.Log($"MineButton: pickingMode = {_mineButton.pickingMode}, enabled = {_mineButton.enabledSelf}, visible = {_mineButton.visible}");
                
                _mineButton.RegisterCallback<PointerDownEvent>(evt =>
                {
                    Debug.Log($"Mine button PointerDownEvent! Position: {evt.position}");
                });
                
                _mineButton.RegisterCallback<ClickEvent>(evt =>
                {
                    Debug.Log("Mine button ClickEvent triggered!");
                    OnBuildingSelected?.Invoke(BuildingType.Mine);
                });
                
                _mineButton.clicked += () =>
                {
                    Debug.Log("Mine button clicked event!");
                    OnBuildingSelected?.Invoke(BuildingType.Mine);
                };
            }
        }

        public void SetButtonActive(BuildingType type, bool isActive)
        {
            var button = type switch
            {
                BuildingType.House => _houseButton,
                BuildingType.Farm => _farmButton,
                BuildingType.Mine => _mineButton,
                _ => null
            };

            if (button != null)
            {
                button.EnableInClassList("active", isActive);
            }
        }
    }
}
