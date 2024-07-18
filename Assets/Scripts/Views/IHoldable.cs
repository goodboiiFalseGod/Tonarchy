using Lean.Touch;

namespace Tonarchy.MiniGame.Views
{
    public interface IHoldable
    {
        public void OnHold(LeanFinger leanFinger);
    }
}