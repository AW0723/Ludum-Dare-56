using System;
using RuntimeNodeEditor;
using TMPro;

/// <summary>A node with one dropdown, whose choice is saved with the graph.</summary>
public abstract class DropdownNode : BehaviorNode
{
    private const string ChoiceKey = "choice";

    public TMP_Dropdown dropdown;

    protected void SetupDropdown<T>() where T : Enum
    {
        dropdown.ClearOptions();
        dropdown.AddOptions(BehaviorTypes.GetDropdownOptions<T>());
    }

    public override void OnSerialize(Serializer serializer) => serializer.Add(ChoiceKey, dropdown.value.ToString());

    public override void OnDeserialize(Serializer serializer)
    {
        if (int.TryParse(serializer.Get(ChoiceKey), out int choice)) { dropdown.value = choice; }
    }
}
