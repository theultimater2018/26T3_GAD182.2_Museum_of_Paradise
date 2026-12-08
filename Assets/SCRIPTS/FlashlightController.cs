using UnityEngine;

namespace KrishnamohanYagneswaran
{
    public class FlashlightController : MonoBehaviour
    {
        public LightFlasah flashlight;
        public KeyCode toggleKey = KeyCode.F;

        void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                flashlight.enabled = !flashlight.enabled;
            }
        }
    }
}
