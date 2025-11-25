#nullable enable

using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.Views
{
    /// <summary>
    /// View для отображения свойств выбранного здания и управления им.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class BuildingPropertiesView : MonoBehaviour
    {
        private UIDocument? _uiDocument;
        private VisualElement? _root;
        private VisualElement? _panel;
        private Label? _nameLabel;
        private Label? _levelLabel;
        private Label? _incomeLabel;
        private Button? _upgradeButton;
        private Button? _moveButton;
        private Button? _deleteButton;

        public event Action? OnUpgradeClicked;
        public event Action? OnMoveClicked;
        public event Action? OnDeleteClicked;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            _root = _uiDocument.rootVisualElement;
            InitializeElements();
        }

        private void InitializeElements()
        {
            _panel = _root.Q<VisualElement>("BuildingPropertiesPanel");
            _nameLabel = _root.Q<Label>("BuildingNameLabel");
            _levelLabel = _root.Q<Label>("BuildingLevelLabel");
            _incomeLabel = _root.Q<Label>("BuildingIncomeLabel");
            _upgradeButton = _root.Q<Button>("UpgradeButton");
            _moveButton = _root.Q<Button>("MoveButton");
            _deleteButton = _root.Q<Button>("DeleteButton");

            _upgradeButton?.RegisterCallback<ClickEvent>(evt => OnUpgradeClicked?.Invoke());
            _moveButton?.RegisterCallback<ClickEvent>(evt => OnMoveClicked?.Invoke());
            _deleteButton?.RegisterCallback<ClickEvent>(evt => OnDeleteClicked?.Invoke());
        }

        public void Show()
        {
            if (_panel != null)
            {
                _panel.RemoveFromClassList("display-none");
                _panel.style.display = DisplayStyle.Flex;
            }
        }

        public void Hide()
        {
            if (_panel != null)
                _panel.style.display = DisplayStyle.None;
        }

        /// <summary>
        /// Обновляет информацию о здании в UI.
        /// </summary>
        /// <param name="name">Название здания.</param>
        /// <param name="level">Текущий уровень.</param>
        /// <param name="income">Доход за тик.</param>
        /// <param name="upgradeCost">Стоимость улучшения.</param>
        /// <param name="canUpgrade">Можно ли улучшить здание.</param>
        public void UpdateBuildingInfo(string name, int level, int income, int upgradeCost, bool canUpgrade)
        {
            if (_nameLabel != null)
                _nameLabel.text = name;
            if (_levelLabel != null)
                _levelLabel.text = $"Level: {level}";
            if (_incomeLabel != null)
                _incomeLabel.text = $"Income: {income} gold/tick";
            if (_upgradeButton != null)
            {
                if (canUpgrade)
                {
                    _upgradeButton.text = $"Upgrade (Cost: {upgradeCost})";
                    _upgradeButton.style.display = DisplayStyle.Flex;
                }
                else
                {
                    _upgradeButton.style.display = DisplayStyle.None;
                }
            }
        }
    }
}
