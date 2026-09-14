using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class RebindScript : MonoBehaviour
{
    public InputActionAsset InputActions;

    private InputActionRebindingExtensions.RebindingOperation m_rebindOperation;

    private InputAction m_interaction;
    private Button m_rebindButton;
    private Label m_rebindLabel;

    private void Awake()
    {
        m_interaction = InputActions.FindAction("Interaction");
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        m_rebindButton = root.Q<Button>("RebindButton");
        m_rebindLabel = root.Q<Label>("RebindLabel");
    }

    private void OnEnable()
    {
        m_rebindButton.clicked += Rebind;
    }

    private void OnDisable()
    {
        m_rebindButton.clicked -= Rebind;
    }

    private void Rebind()
    {
        InputActions.FindActionMap("Player").Disable();
        m_rebindLabel.text = "Choose a new button";
        m_rebindButton.SetEnabled(false);
        m_rebindOperation = m_interaction.PerformInteractiveRebinding().OnComplete(operation => RebindCompleted());
        m_rebindOperation.Start();
    }

    void RebindCompleted()
    {
        m_rebindOperation.Dispose();

        string newBinding = m_interaction.bindings[0].effectivePath;
        m_rebindLabel.text = $"Rebind completed: {newBinding}";
        
        InputActions.FindActionMap("Player").Enable();

        var rebinds = InputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebinds);
    }
}
