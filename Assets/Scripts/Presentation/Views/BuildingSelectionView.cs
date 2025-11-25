#nullable enable

using Domain.Models;
using Repositories;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.Views
{
    [RequireComponent(typeof(UIDocument))]
    public class BuildingSelectionView : MonoBehaviour
    {
        private UIDocument? _uiDocument;
        private VisualElement? _root;
        private VisualElement? _buttonsContainer;
        private readonly Dictionary<BuildingType, Button> _buttons = new();

        public event Action<BuildingType>? OnBuildingSelected;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            _root = _uiDocument.rootVisualElement;
        }

        public void Initialize(BuildingConfigRepository configRepository)
        {
            _buttonsContainer = _root?.Q<VisualElement>("ButtonsContainer");
            
            if (_buttonsContainer == null)
            {
                Debug.LogError("BuildingSelectionView: ButtonsContainer not found in UXML!");
                return;
            }

            _buttonsContainer.Clear();
            _buttons.Clear();

            var configs = configRepository.GetAllConfigs();
            var buttonIndex = 1;

            foreach (var config in configs)
            {
                var button = new Button
                {
                    text = $"{config.Name} ({buttonIndex})"
                };
                
                button.AddToClassList("building-button");
                button.pickingMode = PickingMode.Position;

                var buildingType = config.Type;
                button.clicked += () => OnBuildingSelected?.Invoke(buildingType);

                _buttonsContainer.Add(button);
                _buttons[buildingType] = button;
                
                buttonIndex++;
            }
        }

        public void SetButtonActive(BuildingType type, bool isActive)
        {
            if (_buttons.TryGetValue(type, out var button))
            {
                button.EnableInClassList("active", isActive);
            }
        }
    }
}
