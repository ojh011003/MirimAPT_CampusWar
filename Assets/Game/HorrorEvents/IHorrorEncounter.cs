using UnityEngine.InputSystem;

// Exclusive first-person encounter. Dispose releases camera, input and spawned effects.
internal interface IHorrorEncounter : System.IDisposable
{
    void React();
    void ReadInput(Keyboard keys);
    bool Animate();
}
