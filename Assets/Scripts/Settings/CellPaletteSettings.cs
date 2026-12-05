using UnityEngine;

namespace Netologia.Tactics
{
    [CreateAssetMenu(fileName = "CellPalette", menuName = "Settings/Cell Palette")]
    public class CellPaletteSettings : ScriptableObject
    {
        [SerializeField] private Material _selected;
        [SerializeField] private Material _moveOrAttack;
        [SerializeField] private Material _kingPlayer1;
        [SerializeField] private Material _kingPlayer2;

        public Material Selected => _selected;
        public Material MoveOrAttack => _moveOrAttack;
        public Material KingPlayer1 => _kingPlayer1;
        public Material KingPlayer2 => _kingPlayer2;
    }
}
