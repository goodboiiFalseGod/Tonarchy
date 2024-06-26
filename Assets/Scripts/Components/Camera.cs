namespace Tonarchy.MiniGame.Components
{
    public struct Camera
    {
        public UnityEngine.Camera CameraView;

        public void Init(UnityEngine.Camera camera)
        {
            CameraView = camera;
        }
    }
}
