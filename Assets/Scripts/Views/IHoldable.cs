using Lean.Touch;

namespace Tonarchy.MiniGame.Views
{
    public interface IHoldable
    {
        public void OnHoldStarted(LeanFinger leanFinger);
        public void OnHold(LeanFinger leanFinger);
        public void OnHoldOvered(LeanFinger leanFinger);
        //TODO: better solution needed
        public bool Available();
        public string GetName();
    }
}