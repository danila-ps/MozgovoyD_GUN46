using UnityEngine;
using UnityEngine.UI;

namespace Netologia.Tactics
{
    public class HUD : MonoBehaviour, IHUDHandler
    {
        [SerializeField] private Text _turnText;

        public void SetTurn(Team team)
        {
            if (_turnText == null)
                return;

            _turnText.text = team == Team.Player1 ? "Ход: Player 1" : "Ход: Player 2";
        }
    }
}
