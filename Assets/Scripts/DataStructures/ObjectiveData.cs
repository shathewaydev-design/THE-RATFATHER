using UnityEngine;


public enum ObjectiveType
{
    MainObjective,
    SideObjective
}

public enum ObjectiveStatus
{
    Incomplete,
    Complete
}
[CreateAssetMenu(fileName = "ObjectiveData", menuName = "Scriptable Objects/ObjectiveData")]
public class ObjectiveData : ScriptableObject
{
    public ObjectiveType objectiveType;

    public string objectiveName;

    public string objectiveDescription;

    public ObjectiveStatus objectiveStatus;

    public bool isCall;

    public string callNode; // if there is a call to be made! (isCall == true)

    // may need an objective goal type. However, our level managers may be able to handle such work.

}

