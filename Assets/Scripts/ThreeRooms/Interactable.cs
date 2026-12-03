using System.Collections.Generic;
using UnityEngine;

namespace ParallaxGame
{
    // Interactable
    // -------------------------------------------------------------------------
    // Base class for anything the player can use with the Interact button
    // (levers, notes, and so on). The Interactor script on the player looks for
    // the closest Interactable and shows its prompt.
    public abstract class Interactable : MonoBehaviour
    {
        // Every Interactable in the scene.
        public static readonly List<Interactable> All = new List<Interactable>();

        [SerializeField] protected string prompt = "Interact";

        [Tooltip("How close (in metres) the player must be.")]
        [SerializeField] protected float reach = 2.8f;

        public string Prompt { get { return prompt; } }
        public float Reach { get { return reach; } }

        // Nothing can be used while time is running backward.
        public virtual bool CanInteract
        {
            get { return !RewindController.IsRewinding; }
        }

        // Called when the player presses Interact near this object.
        public abstract void Interact();

        protected virtual void OnEnable() { All.Add(this); }
        protected virtual void OnDisable() { All.Remove(this); }
    }
}
