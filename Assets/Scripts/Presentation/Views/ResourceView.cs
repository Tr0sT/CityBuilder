#nullable enable

using Domain.Models;
using R3;
using System;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace Presentation.Views
{
    [RequireComponent(typeof(UIDocument))]
    public class ResourceView : MonoBehaviour, IInitializable
    {
        [Inject] private ResourceModel _resourceModel = null!;

        private UIDocument? _uiDocument;
        private VisualElement? _root;
        private Label? _goldLabel;
        private IDisposable? _subscription;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            _root = _uiDocument.rootVisualElement;
            InitializeElements();
        }

        public void Initialize()
        {
            if (_resourceModel == null)
                return;
            
            UpdateGold(_resourceModel.Gold.CurrentValue);
            
            _subscription = _resourceModel.Gold.Subscribe(UpdateGold);
        }

        private void OnDestroy()
        {
            _subscription?.Dispose();
        }

        private void InitializeElements()
        {
            _goldLabel = _root.Q<Label>("GoldLabel");
        }

        private void UpdateGold(int amount)
        {
            if (_goldLabel != null)
            {
                _goldLabel.text = amount.ToString();
            }
        }
    }
}
