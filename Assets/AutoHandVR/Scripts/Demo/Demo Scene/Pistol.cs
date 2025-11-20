using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using Random = UnityEngine.Random;

namespace Autohand.Demo{
    public class Pistol : MonoBehaviour
    {
        public Rigidbody body;

        public Transform barrelTip;
        public float hitPower = 1;
        public float recoilPower = 1;
        public float range = 100;
        public LayerMask layer;

        public AudioClip shootSound;
        public float shootVolume = 1f;

        [SerializeField] private BulletHole[] bulletDecals;
        [SerializeField] private ParticleSystem flash;

        [SerializeField] private InputActionProperty _inputActionPropertyRightHand, _inputActionPropertyLeftHand;
        
        [SerializeField] private XRHandControllerLink rightController, leftController;

        [SerializeField] private Trail bulletTrail;
        
        private void Start() {
            if(body == null && GetComponent<Rigidbody>() != null)
                body = GetComponent<Rigidbody>();
        }

        public void Shoot() {
            //Play the audio sound
            if(shootSound)
            {
                AudioSource.PlayClipAtPoint(shootSound, transform.position, shootVolume);
                flash.Play();
                
            }

            //var trail = Instantiate(bulletTrail);
           // trail.transform.position = barrelTip.transform.position;
            BulletHole bulletDecal = bulletDecals[Random.Range(0, bulletDecals.Length)];
            RaycastHit hit;
            if(Physics.Raycast(barrelTip.position, barrelTip.forward, out hit, range, layer)){
                var hitBody = hit.transform.GetComponent<Rigidbody>();
                if(hitBody != null) {
                    Debug.DrawRay(barrelTip.position, (hit.point - barrelTip.position), Color.green, 5);
                    hitBody.GetComponent<Smash>()?.DoSmash();
                    hitBody.AddForceAtPosition((hit.point - barrelTip.position).normalized*hitPower*10, hit.point, ForceMode.Impulse);
                    BulletHole bulletHole = Instantiate(bulletDecal, hit.point, Quaternion.LookRotation(hit.normal));
                    bulletHole.gameObject.transform.SetParent(hit.transform);
                    rightController.TryHapticImpulse( shootSound.length,1.0f);
                    leftController.TryHapticImpulse( shootSound.length,1.0f);
                }
            }
            else
                Debug.DrawRay(barrelTip.position, barrelTip.forward*range, Color.red, 1);

            body.AddForce(barrelTip.transform.up*recoilPower*5, ForceMode.Impulse);
        }

        private void Update()
        {
            // if(rightController.activateAction.)
        }
    }
}
