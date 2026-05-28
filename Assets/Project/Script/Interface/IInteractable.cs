using UnityEngine;

public interface IInteractable 
{
    // Goi khi nguoi choi an E
    void Interact(Transform interacter);

    // Text hien thi goi y
    string GetPromptText();
}
