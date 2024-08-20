using UnityEngine;

namespace Tonarchy.MiniGame.Views
{
    public class SelectionView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _selectionGold;
        [SerializeField] private SpriteRenderer _selectionRed;
        [SerializeField] private SpriteRenderer _selectionGreen;

        public void SetSelection(SelectionType selectionType)
        {
            _selectionGold.gameObject.SetActive(false);
            _selectionRed.gameObject.SetActive(false);
            _selectionGreen.gameObject.SetActive(false);
            
            switch (selectionType)
            {
                case SelectionType.Red:
                    _selectionRed.gameObject.SetActive(true);
                    break;
                case SelectionType.Gold:
                    _selectionGold.gameObject.SetActive(true);
                    break;
                case SelectionType.Green:
                    _selectionGreen.gameObject.SetActive(true);
                    break;
                case SelectionType.Disabled:
                    break;
            }    
        }
        
        public enum SelectionType
        {
            Gold,
            Red,
            Green,
            Disabled
        }
    }
}