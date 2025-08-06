using UnityEngine;

public interface ICharacter
{
    void Move(Vector3 moveDirection);
    void Rotate(Vector3 moveDirection);
}