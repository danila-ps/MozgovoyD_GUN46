using TMPro;
using UnityEngine;

namespace Tactics
{
    public class HUD : MonoBehaviour
    {
        [SerializeField] private TMP_Text _turnText;

        public void ShowTurn(Team team)
        {
            if (team == Team.White)
            {
                _turnText.text = "Turn: White";
            }
            else
            {
                _turnText.text = "Turn: Black";
            }
        }
    }
}