#nullable enable

using System;
using UnityEngine;
using UnityEngine.UIElements;
using UseCases;
using VContainer;

namespace Presentation.Views
{
    [RequireComponent(typeof(UIDocument))]
    public class SaveLoadView : MonoBehaviour
    {
        [Inject] private SaveLoadService _saveLoadService = null!;

        private UIDocument? _uiDocument;
        private VisualElement? _root;
        private Button? _saveButton;
        private Button? _loadButton;
        private Button? _clearButton;
        private Label? _autoSaveTimerLabel;

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            _root = _uiDocument.rootVisualElement;
            InitializeElements();
        }

        private void InitializeElements()
        {
            _saveButton = _root.Q<Button>("SaveButton");
            _loadButton = _root.Q<Button>("LoadButton");
            _clearButton = _root.Q<Button>("ClearButton");
            _autoSaveTimerLabel = _root.Q<Label>("AutoSaveTimerLabel");

            _saveButton?.RegisterCallback<ClickEvent>(evt => _saveLoadService?.Save());
            _loadButton?.RegisterCallback<ClickEvent>(evt => _saveLoadService?.Load());
            _clearButton?.RegisterCallback<ClickEvent>(evt => _saveLoadService?.Clear());
        }

        private void Update()
        {
            if (_autoSaveTimerLabel != null && _saveLoadService != null)
            {
                var seconds = _saveLoadService.GetSecondsUntilAutoSave();
                _autoSaveTimerLabel.text = $"Autosave: {seconds}s";
            }
        }
    }
}
