using UnityEngine; 

namespace Tactics
{
    [CreateAssetMenu(fileName = "CellPalette", menuName = "Tactics/Cell Palette")]
    public class CellPaletteSettings : ScriptableObject
    {
        [SerializeField] private Material _hoverMaterial;
        [SerializeField] private Material _selectedMaterial;
        [SerializeField] private Material _targetMaterial;
        
        public Material HoverMaterial => _hoverMaterial;
        public Material SelectedMaterial => _selectedMaterial;
        public Material TargetMaterial => _targetMaterial;
    }

}