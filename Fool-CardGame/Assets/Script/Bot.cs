using UnityEngine;

namespace FoolGame
{
    public sealed class Bot : MonoBehaviour
    {
        [SerializeField] private Deck _deck;

        // Kept as the callback on the existing scene's Take button.
        public void NoMore()
        {
            if (_deck != null)
                _deck.Take();
        }
    }
}
