namespace Tonarchy.MiniGame.Components
{
    public struct CameraComponent
    {
        public UnityEngine.Camera CameraView;

        public void Init(UnityEngine.Camera camera)
        {
            CameraView = camera;
        }
    }
}
