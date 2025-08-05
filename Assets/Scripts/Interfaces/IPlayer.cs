using UnityEngine;

public interface IPlayer
{
    void Move(float horizontalInput, float verticalInput);
    void Rotate(float horizontalInput, float verticalInput);
    void Mow();
    void StopMowing();
}