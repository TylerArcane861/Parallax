using UnityEngine;

public class ExaminableObject : MonoBehaviour
{
    // This is the message that will appear when the object is examined.
    // [TextArea] gives us a larger text box in the Inspector.
    [TextArea(3, 6)]
    [SerializeField]
    private string examinationMessage =
        "There is nothing unusual about this object.";

    // This method will be called when the Player examines the object.
    public void Examine()
    {
        // For now, the message will appear in Unity's Console.
        Debug.Log(examinationMessage);
    }
}