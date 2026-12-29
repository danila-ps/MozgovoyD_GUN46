using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tactics
{

    public class Cell : MonoBehaviour,
        IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
        {
            private const float UnitHeight = 0.2f;

            [SerializeField] private MeshRenderer _meshRenderer;

            public event Action<Cell> Clicked;

            public int X { get; private set; }
            public int Y { get; private set; }
            public Unit Unit { get; set; }

          public Vector3 UnitPosition => transform.position + Vector3.up * UnitHeight;

          private Material _baseMaterial;
          private CellPaletteSettings _palette;
          private bool _isHovered;
          private bool _isSelected;
          private bool _isTarget;

          public void Init(int x, int y, Material baseMaterial, CellPaletteSettings palette)
        {
            X = x;
            Y = y;
            _baseMaterial = baseMaterial;
            _palette = palette;
            UpdateView();
        }

          public void OnPointerEnter(PointerEventData eventData)
        {
            _isHovered = true;
            UpdateView();
        }

          public void OnPointerExit(PointerEventData eventData)
        {
           _isHovered = false; 
           UpdateView();
        }

        public void OnPointerClick(PointerEventData eventData)

        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
             }
            
            if (Clicked != null)

            {
                Clicked(this);
                
                }
        }

        public void SetSelected(bool value)
        {
            _isSelected = value;
            UpdateView();
        }

        public void SetTarget(bool value)
        {
            _isTarget = value;
            UpdateView();
        }
        
        private void UpdateView()
        {
            if (_isSelected)

            {
                _meshRenderer.sharedMaterial = _palette.SelectedMaterial;


            }

            else if (_isHovered)
            {
                _meshRenderer.sharedMaterial = _palette.HoverMaterial;


            }

            else if (_isTarget)

            {
                _meshRenderer.sharedMaterial = _palette.TargetMaterial;


            }

            else

            {
                _meshRenderer.sharedMaterial = _baseMaterial;


            }


        }

    
        }

}